using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using AngelLoader.DataClasses;
using AngelLoader.Forms.CustomControls.LazyLoaded;
using AngelLoader.Forms.WinFormsNative;
using JetBrains.Annotations;
using static AngelLoader.Global;
using static AngelLoader.Misc;
using static AngelLoader.Utils;

namespace AngelLoader.Forms.CustomControls;

public sealed partial class DataGridViewCustom : DataGridView, IDarkable
{
    #region Selected band indexes

    /*
    Normally, to get the selected items, you would either get SelectedRows (which builds an entire list of row
    objects every single time you call it), or else you would iterate the Rows collection and check each row's
    Selected value. However, a Row object has a bunch of lazy init crap it has to run the first time it's pulled
    out of the Rows array (which SelectedRows also does!), and so even though you're not allocating and copying
    an entire other Row collection, you're still taking a massive performance hit. However, 99% of the time what
    you actually want is just the selected indexes so you can look them up in the backing array of FanMission
    objects, and you don't care about the Row objects at all. So, there's a private field that's a linked list
    that stores the selected indexes at all times. Literally when you call SelectedRows all it does is allocate
    a new Row collection and then iterate the entire selected index linked list, copying the Row at each index
    in the Row object collection to the new collection. It does nothing else. So it's completely safe to just
    directly access this linked list of indexes as it requires no allocation and has no per-item init either.
    But of course... it's private. So we do some reflection crap to get at it, and get the obvious thing you
    would want.
    */

    private static readonly FieldInfo? _selectedBandIndexes_FieldInfo;
    private static bool? _selectedBandIndexes_IsInt;

    static DataGridViewCustom()
    {
        try
        {
            _selectedBandIndexes_FieldInfo =
                typeof(DataGridView)
                .GetField(
                    WinFormsReflection.DGV_SelectedBandIndexesFieldName,
                    BindingFlags.Instance | BindingFlags.NonPublic);

            /*
            The internal DataGridView code checks if the enumerator is disposable. In this case it's not, but if
            it was, we wouldn't really know if disposing it ourselves would mess up the internals by putting
            things in a state they're not supposed to be in, so if it's disposable then just fail and call it a
            day.
            */
            if (_selectedBandIndexes_FieldInfo != null)
            {
                Type? _selectedBandIndexes_FieldType = _selectedBandIndexes_FieldInfo.FieldType;
                if (_selectedBandIndexes_FieldType != null)
                {
                    object? instance = Activator.CreateInstance(
                        type: _selectedBandIndexes_FieldType,
                        bindingAttr: BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                        binder: null,
                        args: new object[] { },
                        culture: CultureInfo.InvariantCulture);

                    if (instance is IEnumerable enumerableInstance)
                    {
                        IEnumerable<MethodInfo>? enumerableClassMethods =
                            enumerableInstance
                            .GetType()
                            .GetRuntimeMethods();

                        if (enumerableClassMethods != null)
                        {
                            MethodInfo? getEnumeratorMethodInfo =
                                enumerableClassMethods.FirstOrDefault(
                                    x => x.Name == "GetEnumerator" ||
                                    x.Name.EndsWith(".GetEnumerator"));

                            if (getEnumeratorMethodInfo != null)
                            {
                                object? enumeratorInstance = getEnumeratorMethodInfo
                                    .Invoke(enumerableInstance, new object[] { });

                                if (enumeratorInstance is IDisposable disposable)
                                {
                                    disposable.Dispose();
                                    _selectedBandIndexes_FieldInfo = null;
                                    _selectedBandIndexes_IsInt = false;
                                }
                            }
                        }
                    }
                }
            }
        }
        catch
        {
            _selectedBandIndexes_FieldInfo = null;
            _selectedBandIndexes_IsInt = false;
        }
    }

    // It's a non-generic IEnumerable, not an IEnumerable<int>, but we check if its items are int before returning
    // true, so we can just call the type int in foreach loops and it will work.
    internal bool TryGetSelectedIndexEnumerable([NotNullWhen(true)] out IEnumerable? result)
    {
        try
        {
            if (_selectedBandIndexes_IsInt != false &&
                _selectedBandIndexes_FieldInfo != null &&
                // The field is not readonly, so even though it isn't ever assigned outside of the constructor
                // currently, in theory it could be, so we can't cache its value safely.
                _selectedBandIndexes_FieldInfo.GetValue(this) is IEnumerable enumerable)
            {
                /*
                As the field is a non-generic IEnumerable that doesn't specify its type, it could in theory be
                something other than int. So do a one-time hacky thing to find out. If there are no items in the
                enumerable, then the check will be skipped and we'll just return it, but an empty list is safe
                since we can't hit any items in it.
                */
                if (_selectedBandIndexes_IsInt == null)
                {
                    foreach (object? item in enumerable)
                    {
                        _selectedBandIndexes_IsInt = item is int;
                        if (_selectedBandIndexes_IsInt == false)
                        {
                            result = null;
                            return false;
                        }
                        break;
                    }
                }

                result = enumerable;
                return true;
            }

            result = null;
            return false;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    #endregion

    private MainForm _owner = null!;

    private readonly Color DefaultRowBackColor;

    private bool _mouseHere;
    private int _mouseDownOnHeader = -1;

    internal bool SuppressSelectionEvent;

    #region Sort

    internal Column CurrentSortedColumn;
    internal SortDirection CurrentSortDirection = SortDirection.Ascending;

    #endregion

    internal readonly SelectedFM CurrentSelFM = new();

    internal readonly GameTabsState GameTabsState = new();

    #region Filter

    internal readonly Filter Filter = new();
    internal readonly ListFast<int> FilterShownIndexList = new(0);

    #endregion

    private bool _darkModeEnabled;
    [PublicAPI]
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool DarkModeEnabled
    {
        set
        {
            if (_darkModeEnabled == value) return;
            _darkModeEnabled = value;

            if (_darkModeEnabled)
            {
                BackgroundColor = DarkColors.Fen_DarkBackground;
                RowsDefaultCellStyle.ForeColor = DarkColors.Fen_DarkForeground;
                RowsDefaultCellStyle.BackColor = DarkColors.Fen_DarkBackground;
            }
            else
            {
                BackgroundColor = SystemColors.ControlDark;
                RowsDefaultCellStyle.ForeColor = SystemColors.ControlText;
                RowsDefaultCellStyle.BackColor = SystemColors.Window;
            }
        }
    }

    public DataGridViewCustom()
    {
        DoubleBuffered = true;
        DefaultRowBackColor = DefaultCellStyle.BackColor;
    }

    #region Public methods

    #region Init

    internal void SetOwner(MainForm owner) => _owner = owner;

    #endregion

    internal Font GetDefaultCellStyleFontOrFallback => DefaultCellStyle.Font ?? Font;

    #region Get FM / FM data

    /// <summary>
    /// Gets the FM at <paramref name="index"/>, taking the currently set filters into account.
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    internal FanMission GetFMFromIndex(int index) => FMsViewList[FilterShownIndexList[index]];

    /// <summary>
    /// Gets the currently selected FM, taking the currently set filters into account.
    /// </summary>
    /// <returns></returns>
    internal FanMission GetMainSelectedFM()
    {
        AssertR(GetRowSelectedCount() > 0, nameof(GetMainSelectedFM) + ": no rows selected!");
        AssertR(MainSelectedRow != null, nameof(MainSelectedRow) + " is null when it shouldn't be");

        return GetFMFromIndex(MainSelectedRow!.Index);
    }

    internal readonly struct FanMissionEnumerable : IEnumerable<FanMission>
    {
        private readonly DataGridViewCustom _dgv;
        private readonly IEnumerable _indexes;

        public FanMissionEnumerable(DataGridViewCustom dgv, IEnumerable indexes)
        {
            _indexes = indexes;
            _dgv = dgv;
        }

        public IEnumerator<FanMission> GetEnumerator()
        {
            foreach (int index in _indexes)
            {
                yield return _dgv.GetFMFromIndex(index);
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    internal IEnumerable<FanMission> GetSelectedFMs_Enumerable()
    {
        return TryGetSelectedIndexEnumerable(out IEnumerable? indexes)
            ? new FanMissionEnumerable(this, indexes)
            : GetSelectedFMs_Slow();
    }

    /// <summary>
    /// Order is not guaranteed. Seems to be in reverse order currently but who knows. Use <see cref="GetSelectedFMs_InOrder"/>
    /// if you need them in visual order.
    /// </summary>
    /// <returns></returns>
    internal FanMission[] GetSelectedFMs()
    {
        if (TryGetSelectedIndexEnumerable(out IEnumerable? indexes))
        {
            int selectedRowCount = GetRowSelectedCount();

            FanMission[] ret = new FanMission[selectedRowCount];

            int i = 0;
            foreach (int index in indexes)
            {
                ret[i] = GetFMFromIndex(index);
                i++;
            }

            return ret;
        }
        else
        {
            return GetSelectedFMs_Slow();
        }
    }

    private FanMission[] GetSelectedFMs_Slow()
    {
        DataGridViewSelectedRowCollection selRows = SelectedRows;
        FanMission[] ret = new FanMission[selRows.Count];
        for (int i = 0; i < selRows.Count; i++)
        {
            ret[i] = GetFMFromIndex(selRows[i].Index);
        }

        return ret;
    }

    private DataGridViewRow[] GetOrderedRowsArray()
    {
        // DataGridViewSelectedRowCollection has no sort methods, so let's munge it around ten thousand times
        // until something usable comes out the other end.
        return SelectedRows.Cast<DataGridViewRow>().OrderBy(static x => x.Index).ToArray();
    }

    private int[] GetOrderedRowIndexesArray(IEnumerable indexes, int count)
    {
        int[] ret = new int[count];

        int i = 0;
        foreach (int index in indexes)
        {
            ret[i] = index;
            i++;
        }

        Array.Sort(ret);

        return ret;
    }

    /// <summary>
    /// Use this if you need the FMs in visual order, but take a (probably minor-ish) perf/mem hit.
    /// </summary>
    /// <returns></returns>
    internal FanMission[] GetSelectedFMs_InOrder()
    {
        if (TryGetSelectedIndexEnumerable(out IEnumerable? indexes))
        {
            int selectedRowCount = GetRowSelectedCount();
            int[] sortedIndexes = GetOrderedRowIndexesArray(indexes, selectedRowCount);

            FanMission[] ret = new FanMission[selectedRowCount];

            for (int i = 0; i < selectedRowCount; i++)
            {
                ret[i] = GetFMFromIndex(sortedIndexes[i]);
            }

            return ret;
        }
        else
        {
            DataGridViewRow[] selRows = GetOrderedRowsArray();

            FanMission[] ret = new FanMission[selRows.Length];
            for (int i = 0; i < selRows.Length; i++)
            {
                ret[i] = GetFMFromIndex(selRows[i].Index);
            }

            return ret;
        }
    }

    /// <summary>
    /// Use this if you need the FMs in visual order, but take a (probably minor-ish) perf/mem hit.
    /// </summary>
    /// <returns></returns>
    internal ListFast<FanMission> GetSelectedFMs_InOrder_List()
    {
        if (TryGetSelectedIndexEnumerable(out IEnumerable? indexes))
        {
            int selectedRowCount = GetRowSelectedCount();
            int[] sortedIndexes = GetOrderedRowIndexesArray(indexes, selectedRowCount);

            ListFast<FanMission> ret = new(selectedRowCount);

            for (int i = 0; i < selectedRowCount; i++)
            {
                ret.AddFast(GetFMFromIndex(sortedIndexes[i]));
            }

            return ret;
        }
        else
        {
            DataGridViewRow[] selRows = GetOrderedRowsArray();

            ListFast<FanMission> ret = new(selRows.Length);
            foreach (DataGridViewRow selRow in selRows)
            {
                ret.AddFast(GetFMFromIndex(selRow.Index));
            }

            return ret;
        }
    }

    internal int GetIndexFromInstalledName(string installedName, bool findNearest, int defaultValue = 0)
    {
        if (installedName.IsEmpty()) return defaultValue;

        for (int i = 0; i < FilterShownIndexList.Count; i++)
        {
            if (GetFMFromIndex(i).InstalledDir.EqualsI(installedName)) return i;
        }

        if (findNearest)
        {
            /*
            Handle the degenerate case where the FMs list is very large and the first half has just been filtered
            out. In that case, if the FMs list was 25,000 long, we'd be searching through the first half (12,500)
            and for each item doing a linear search through the filtered shown list (also 12,500), for a nasty
            O(n2) situation.
            */
            Dictionary<int, int> shownIndexHash = new(FilterShownIndexList.Count);
            for (int i = 0; i < FilterShownIndexList.Count; i++)
            {
                shownIndexHash[FilterShownIndexList[i]] = i;
            }

            for (int i = 0; i < FMsViewList.Count; i++)
            {
                if (FMsViewList[i].InstalledDir.EqualsI(installedName))
                {
                    for (int j = i; j < FMsViewList.Count; j++)
                    {
                        if (shownIndexHash.TryGetValue(j, out int index)) return index;
                    }
                    for (int j = i; j > 0; j--)
                    {
                        if (shownIndexHash.TryGetValue(j, out int index)) return index;
                    }
                    break;
                }
            }
        }

        return defaultValue;
    }

    internal SelectedFM GetMainSelectedFMPosInfo() =>
        !RowSelected()
            ? new SelectedFM { InstalledName = "", IndexFromTop = 0 }
            : GetFMPosInfoFromIndex(index: MainSelectedRow!.Index);

    internal SelectedFM GetFMPosInfoFromIndex(int index)
    {
        SelectedFM ret = new() { InstalledName = "", IndexFromTop = 0 };

        // TODO/BUG: GetFMPosInfoFromIndex(): This is a leftover from when this just got the selection, instead of an explicit index.
        // I'm pretty sure this never gets hit in practice, but the Delete code ends up calling this and
        // I haven't checked that code thoroughly. All other callsites appear to not be able to hit this.
        // If we can determine this never gets hit, we should remove it because it's unintended logic (but
        // we just want to know we don't accidentally depend on it).
        // But we should replace it with a RowCount > 0 check, because this also implicitly guards against
        // that, and we do want that guard check.
        if (!RowSelected()) return ret;

        bool readmeMaximized = _owner.MainSplitContainer.FullScreen;

        int firstDisplayed = readmeMaximized
            ? _owner._storedFMsDGVFirstDisplayedScrollingRowIndex
            : FirstDisplayedScrollingRowIndex;
        int lastDisplayed = firstDisplayed +
                            (readmeMaximized
                                ? _owner._storedFMsDGVDisplayedRowCountFalse
                                : DisplayedRowCount(false));

        int indexFromTop = index >= firstDisplayed && index <= lastDisplayed
            ? index - firstDisplayed
            : (readmeMaximized ? _owner._storedFMsDGVDisplayedRowCountTrue : DisplayedRowCount(true)) / 2;

        ret.InstalledName = GetFMFromIndex(index).InstalledDir;
        ret.IndexFromTop = indexFromTop;
        return ret;
    }

    #endregion

    /// <summary>
    /// Returns true if any row is selected, false if no rows exist or none are selected.
    /// </summary>
    /// <returns></returns>
    internal bool RowSelected() => GetRowSelectedCount() > 0;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal int GetRowSelectedCount()
    {
        // Since we're full-row select, one row will be ColumnsCount cells selected. Avoids having to make a
        // heavy SelectedRows call.
        return GetCellCount(DataGridViewElementStates.Selected) / ColumnCount;
    }

    internal bool MultipleFMsSelected() => GetRowSelectedCount() > 1;

    internal void SelectSingle(int index, bool suppressSelectionChangedEvent = false)
    {
        try
        {
            if (suppressSelectionChangedEvent) SuppressSelectionEvent = true;

            // Stops the no-FM-selected code from being run (would clear the FM tabs area(s) etc.) causing flicker.
            // Because clearing the selection is just some stupid crap we have to do to make one be selected,
            // so it shouldn't count as actually having none selected.
            using (new DisableZeroSelectCode(_owner))
            {
                ClearSelection();
                SetSelectedRowCore(index, true);
            }
        }
        finally
        {
            if (suppressSelectionChangedEvent) SuppressSelectionEvent = false;
        }
    }

    #region Get and set columns

    internal ColumnDataArray GetColumnData()
    {
        ColumnDataArray columns = new();

        for (int i = 0; i < Columns.Count; i++)
        {
            DataGridViewColumn dgvColumn = Columns[i];
            ColumnData column = columns[i];
            column.Id = (Column)dgvColumn.Index;
            column.DisplayIndex = dgvColumn.DisplayIndex;
            column.Visible = dgvColumn.Visible;
            column.Width = dgvColumn.Width;
        }

        return columns.OrderById();
    }

    internal void SetColumnData(Lazy_FMsDGV_ColumnHeaderMenu menu, ColumnDataArray columnData)
    {
        retry:
        #region Important

        // IMPORTANT (SetColumnData):
        // Do not remove! DataGridViewColumn.DisplayIndex changes the DisplayIndex of other columns when you
        // set it. That means we can't step through columns in order and set their DisplayIndex to whatever
        // it should be; instead we have to step through DisplayIndexes in order and assign them to whatever
        // column they should be assigned to.

        // Wrong:
        // Column[0].DisplayIndex = 4; Column[1].DisplayIndex = 12; etc.

        // Right:
        // Column[10].DisplayIndex = 0; Column[3].DisplayIndex = 1; etc.

        ColumnDataArray columnDataSorted = columnData.OrderByDisplayIndex();

        #endregion

        try
        {
            foreach (ColumnData colData in columnDataSorted)
            {
                DataGridViewColumn col = Columns[(int)colData.Id];

                col.DisplayIndex = colData.DisplayIndex;
                if (col.Resizable == DataGridViewTriState.True) col.Width = colData.Width;
                MakeColumnVisible(col, colData.Visible);

                menu.SetColumnChecked((int)colData.Id, colData.Visible);
            }
        }
        // Last line of defense fallback in case against all odds an invalid state has made it this far
        catch
        {
            ResetColumnDisplayIndexes(columnData);
            goto retry;
        }
    }

    #endregion

    /// <summary>
    /// If you don't have an actual cell selected (indicated by its header being blue) and you try to move
    /// with the keyboard, it pops back to the top item. This fixes that, and is called wherever appropriate.
    /// </summary>
    internal void SelectProperly(bool suspendResume = true)
    {
        if (Rows.Count == 0 || Columns.Count == 0 || !RowSelected())
        {
            return;
        }

        // Crappy mitigation for losing horizontal scroll position, not perfect but better than nothing
        int origHSO = HorizontalScrollingOffset;

        // Note: we need to do this null check here, otherwise we get an exception that doesn't get caught(!!!)
        int columnIndexToSelect = FirstDisplayedCell?.ColumnIndex ?? 0;

        try
        {
            if (TryGetSelectedIndexEnumerable(out IEnumerable? indexes))
            {
                foreach (int index in indexes)
                {
                    SetSelectedCellCore(columnIndexToSelect, index, true);
                    break;
                }
            }
            else
            {
                SelectedRows[0].Cells[columnIndexToSelect].Selected = true;
            }
        }
        catch
        {
            // It can't be selected for whatever reason. Oh well.
        }

        try
        {
            if (suspendResume) this.SuspendDrawing();
            if (HorizontalScrollBar.Visible && HorizontalScrollingOffset != origHSO)
            {
                HorizontalScrollingOffset = origHSO;
            }
        }
        catch
        {
            // ignore
        }
        finally
        {
            if (suspendResume) this.ResumeDrawing();
        }
    }

    internal void MakeColumnVisible(DataGridViewColumn column, bool visible)
    {
        column.Visible = visible;
        // Fix for zero-height glitch when Rating column gets swapped out when all columns are hidden
        try
        {
            column.Width++;
            column.Width--;
        }
        // stupid OCD check in case adding 1 would take us over 65536
        catch (ArgumentOutOfRangeException)
        {
            column.Width--;
            column.Width++;
        }
    }

    internal void SendKeyDown(KeyEventArgs e) => OnKeyDown(e);

    #endregion

    #region Event overrides

    // Stupid bloody SelectedRows rebuilds itself EVERY. TIME. YOU. CALL. IT.
    // So cache the frigging thing so we don't do a full rebuild if we haven't changed.
    private DataGridViewSelectedRowCollection? _selectedRowsCached;
    [Browsable(false)]
    public new DataGridViewSelectedRowCollection SelectedRows => _selectedRowsCached ??= base.SelectedRows;

    internal DataGridViewRow? MainSelectedRow;

    // Better, faster (especially with a large selection set) way of doing the hack that prevents the glitched
    // last row on first jump-to-end when the end is scrolled offscreen.
    internal bool RefreshOnScrollHack;
    private bool _fmsListOneTimeHackRefreshDone;
    ///<inheritdoc cref="DataGridView.FirstDisplayedScrollingRowIndex"/>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public new int FirstDisplayedScrollingRowIndex
    {
        get => base.FirstDisplayedScrollingRowIndex;
        set
        {
            bool needsResume = false;
            try
            {
                // The hack only works when owner form is visible, and it's only done once, so don't waste it.
                if (!_fmsListOneTimeHackRefreshDone && _owner.Visible)
                {
                    needsResume = true;
                    this.SuspendDrawing();

                    try { base.FirstDisplayedScrollingRowIndex++; } catch {/* ignore */}
                    try { base.FirstDisplayedScrollingRowIndex--; } catch {/* ignore */}
                    _fmsListOneTimeHackRefreshDone = true;
                }
                base.FirstDisplayedScrollingRowIndex = value;
            }
            finally
            {
                // Don't refresh cause we'll refresh automatically as a result of the scrolling, and calling
                // Refresh() just causes visual issues and/or is slow
                // But ALSO still invalidate if not refreshing because otherwise the middle-click centering
                // breaks!
                if (needsResume) this.ResumeDrawing(invalidateInsteadOfRefresh: !RefreshOnScrollHack);
            }
        }
    }

    private void SetMainSelectedRow()
    {
        if (GetRowSelectedCount() == 0)
        {
            MainSelectedRow = null;
        }
        else
        {
            if (MainSelectedRow == null || GetRowSelectedCount() == 1)
            {
                // Need to make a SelectedRows call here, can't set CurrentRow for example because that ends
                // up causing bad behavior when right-clicking to open the menu.
                // In theory this should only ever be 1 long anyway.
                MainSelectedRow = SelectedRows[0];
            }
            _owner.UpdateUIControlsForMultiSelectState(GetMainSelectedFM());
        }
    }

    internal void SetRowSelected(int index, bool selected, bool suppressEvent)
    {
        try
        {
            if (suppressEvent) SuppressSelectionEvent = true;
            SetSelectedRowCore(index, selected);
        }
        finally
        {
            if (suppressEvent) SuppressSelectionEvent = false;
        }
    }

    protected override void OnSelectionChanged(EventArgs e)
    {
        if (!_owner.AboutToClose)
        {
            _selectedRowsCached = null;
            if (!SuppressSelectionEvent) SetMainSelectedRow();
        }
        base.OnSelectionChanged(e);
    }

    protected override void OnRowsAdded(DataGridViewRowsAddedEventArgs e)
    {
        _selectedRowsCached = null;
        base.OnRowsAdded(e);
    }

    protected override void OnRowsRemoved(DataGridViewRowsRemovedEventArgs e)
    {
        _selectedRowsCached = null;
        base.OnRowsRemoved(e);
    }

    protected override void OnColumnAdded(DataGridViewColumnEventArgs e)
    {
        // Allows the highlight-removal hack to work. See the custom header cell class for details.
        if (!DesignMode &&
            e.Column.HeaderCell is not DataGridViewColumnHeaderCellCustom)
        {
            e.Column.HeaderCell = new DataGridViewColumnHeaderCellCustom();
        }

        base.OnColumnAdded(e);
    }

    #region Mouse

    protected override void OnCellMouseDown(DataGridViewCellMouseEventArgs e)
    {
        // Prevent the last selected row from being de-selected - that would put us into an undefined state!
        Keys modifierKeys = ModifierKeys;
        if (modifierKeys is Keys.Control or (Keys.Control | Keys.Shift) &&
            RowCount > 0 &&
            GetRowSelectedCount() == 1 &&
            Rows[e.RowIndex].Selected)
        {
            return;
        }
        base.OnCellMouseDown(e);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _mouseHere = true;
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _mouseHere = false;
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            HitTestInfo ht = HitTest(e.X, e.Y);
            if (ht.Type == DataGridViewHitTestType.ColumnHeader)
            {
                _mouseDownOnHeader = ht.ColumnIndex;
            }
        }

        if (!StartColumnResize(e)) return;
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) _mouseDownOnHeader = -1;

        if (!EndColumnResize(e)) return;
        base.OnMouseUp(e);
    }

    protected override void OnDoubleClick(EventArgs e)
    {
        // This particular order of calls allows the double-click-to-autosize feature to work again. I don't
        // know why it does really, but I'm willing to take what works at this point.
        CancelColumnResize();
        base.OnMouseDown((MouseEventArgs)e);
        base.OnDoubleClick(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (!DoColumnResize(e)) return;
        base.OnMouseMove(e);
    }

    #endregion

    #region Paint

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (!_darkModeEnabled) return;

        if (BorderStyle == BorderStyle.FixedSingle)
        {
            e.Graphics.DrawRectangle(DarkColors.GreySelectionPen, 0, 0, ClientRectangle.Width - 1, ClientRectangle.Height - 1);
        }

        if (VerticalScrollBar.Visible && HorizontalScrollBar.Visible)
        {
            int vertScrollBarWidth = SystemInformation.VerticalScrollBarWidth;
            int horzScrollBarHeight = SystemInformation.HorizontalScrollBarHeight;
            e.Graphics.FillRectangle(DarkColors.DarkBackgroundBrush,
                VerticalScrollBar.Left,
                HorizontalScrollBar.Top,
                vertScrollBarWidth,
                horzScrollBarHeight);
        }
    }

    protected override void OnRowPrePaint(DataGridViewRowPrePaintEventArgs e)
    {
        base.OnRowPrePaint(e);

        if (_darkModeEnabled) return;

        // Coloring the recent rows here because if we do it in _CellValueNeeded, we get a brief flash of the
        // default white-background cell color before it changes.
        if (!_owner.CellValueNeededDisabled && FilterShownIndexList.Count > 0)
        {
            FanMission fm = GetFMFromIndex(e.RowIndex);

            // @DGV(OnRowPrePaint): We access Rows here, and it's called repeatedly, but since we're only going
            // to be drawing a relatively small number of rows (as many as will fit on screen), it's not really
            // a problem in practice.
            Rows[e.RowIndex].DefaultCellStyle.BackColor =
                fm.MarkedUnavailable
                    ? DarkColors.DGV_UnavailableColorLight
                    : fm.Pinned
                        ? DarkColors.DGV_PinnedBackgroundLight
                        : fm.MarkedRecent
                            ? DarkColors.DGV_RecentHighlightColorLight
                            : DefaultRowBackColor;
        }
    }

    private void DrawPinIconIfNeeded(DataGridViewCellPaintingEventArgs e, FanMission fm, bool isSelected)
    {
        bool fmShouldBePinned = fm.Pinned && !_owner.GetShowUnavailableFMsFilter();
        if (!fmShouldBePinned) return;
        if (e.CellStyle == null) return;
        if (e.Graphics == null) return;

        if ((this.Columns[(int)Column.Title].Visible &&
             e.ColumnIndex == (int)Column.Title) ||
            (!this.Columns[(int)Column.Title].Visible &&
             this.Columns[(int)Column.Archive].Visible &&
             e.ColumnIndex == (int)Column.Archive) ||
            (!this.Columns[(int)Column.Title].Visible &&
             !this.Columns[(int)Column.Archive].Visible &&
             this.Columns[(int)Column.Author].Visible &&
             e.ColumnIndex == (int)Column.Author))
        {
            float sliceOfCellHeight = (e.CellBounds.Height - 1) - GetValueFromPercent_Float(36, e.CellBounds.Height);
            RectangleF pinGlyphRect = new()
            {
                X = e.CellBounds.Left + (sliceOfCellHeight / 4),
                Y = e.CellBounds.Top + (sliceOfCellHeight / 4),
                Width = sliceOfCellHeight,
                Height = sliceOfCellHeight,
            };

            e.CellStyle.Padding = e.CellStyle.Padding with { Left = (int)pinGlyphRect.Width + (int)((int)pinGlyphRect.Width / 2.5f) };

            if (!_darkModeEnabled)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                e.Handled = true;
            }

            Brush foreColorBrush = _darkModeEnabled
                ? DarkColors.Fen_DarkForegroundBrush
                : isSelected ? SystemBrushes.HighlightText : SystemBrushes.ControlText;

            SmoothingMode oldSmoothingMode = e.Graphics.SmoothingMode;
            Matrix oldTransform = e.Graphics.Transform;
            try
            {
                e.Graphics.SmoothingMode = SmoothingMode.HighQuality;

                Images.FitRectInBounds(
                    e.Graphics,
                    Images.PinGPathBounds,
                    pinGlyphRect
                );
                e.Graphics.FillPath(foreColorBrush, Images.PinGPath);
            }
            finally
            {
                e.Graphics.Transform = oldTransform;
                e.Graphics.SmoothingMode = oldSmoothingMode;
            }
        }
    }

    protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
    {
        base.OnCellPainting(e);

        if (e.Graphics == null) return;

        bool isSelected = (e.State & DataGridViewElementStates.Selected) != 0;

        if (!_darkModeEnabled)
        {
            if (e is { RowIndex: > -1, CellStyle: not null })
            {
                FanMission fm = GetFMFromIndex(e.RowIndex);
                DrawPinIconIfNeeded(e, fm, isSelected);
            }

            return;
        }

        // This is for having different colored grid lines in recent-highlighted rows.
        // That way, we can get a good, visible separator color for all cases by just having two.

        if (e.RowIndex > -1)
        {
            FanMission fm = GetFMFromIndex(e.RowIndex);

            #region Paint cell background

            SolidBrush bgBrush = isSelected
                ? DarkColors.BlueSelectionBrush
                : fm.MarkedUnavailable
                    ? DarkColors.Fen_RedHighlightBrush
                    : fm.Pinned
                        ? DarkColors.DGV_PinnedBackgroundDarkBrush
                        : fm.MarkedRecent
                            ? DarkColors.Fen_DGVCellBordersBrush
                            : DarkColors.Fen_DarkBackgroundBrush;

            e.Graphics.FillRectangle(bgBrush, e.CellBounds);

            #endregion

            #region Draw content

            if (e.CellStyle != null)
            {
                e.CellStyle.ForeColor = isSelected
                    ? DarkColors.Fen_HighlightText
                    : DarkColors.Fen_DarkForeground;

                DrawPinIconIfNeeded(e, fm, isSelected);
            }

            e.Paint(e.CellBounds, DataGridViewPaintParts.ContentForeground);

            #endregion

            #region Draw cell borders

            bool needsDarkBorder = fm.MarkedUnavailable || fm.MarkedRecent;

            Pen borderPen = needsDarkBorder
                ? DarkColors.Fen_DarkBackgroundPen
                : DarkColors.Fen_DGVCellBordersPen;

            FanMission nextFM;
            Pen bottomBorderPen =
                needsDarkBorder &&
                e.RowIndex < RowCount - 1 &&
                !(nextFM = GetFMFromIndex(e.RowIndex + 1)).MarkedUnavailable &&
                !nextFM.MarkedRecent
                    ? DarkColors.Fen_DGVCellBordersPen
                    : borderPen;

            // Bottom
            e.Graphics.DrawLine(
                bottomBorderPen,
                e.CellBounds.X,
                e.CellBounds.Y + (e.CellBounds.Height - 1),
                e.CellBounds.X + (e.CellBounds.Width - 2),
                e.CellBounds.Y + (e.CellBounds.Height - 1)
            );

            // Right
            e.Graphics.DrawLine(
                borderPen,
                e.CellBounds.X + (e.CellBounds.Width - 1),
                e.CellBounds.Y,
                e.CellBounds.X + (e.CellBounds.Width - 1),
                e.CellBounds.Y + (e.CellBounds.Height - 1)
            );

            #endregion

            e.Handled = true;
        }

        #region Draw column headers

        /*
        @DarkModeNote(DGV headers):
        -Header painting appears to happen in DataGridViewColumnHeaderCell.PaintPrivate() - look here for
        precise text bounds calculations etc.
        */
        if (e.RowIndex == -1)
        {
            int displayIndex = Columns[e.ColumnIndex].DisplayIndex;

            bool mouseOver = e.CellBounds.Contains(this.ClientCursorPos());

            // If we wanted to match classic mode, this is what we would use to start with
            /*
            Rectangle selectionRect = new(
                e.CellBounds.X + 2,
                e.CellBounds.Y + 2,
                e.CellBounds.Width - 2,
                e.CellBounds.Height - 3);
            */

            // For now, we're just simplifying and not drawing all the fussy borders of the classic mode.
            // This way looks perfectly fine in dark mode and saves work.
            Rectangle selectionRect = e.CellBounds with { Height = e.CellBounds.Height - 1 };

            e.Graphics.FillRectangle(DarkColors.GreyBackgroundBrush, e.CellBounds);

            if (!mouseOver)
            {
                e.Graphics.DrawLine(
                    DarkColors.GreySelectionPen,
                    e.CellBounds.X + e.CellBounds.Width - 1,
                    0,
                    e.CellBounds.X + e.CellBounds.Width - 1,
                    e.CellBounds.Y + e.CellBounds.Height - 1);
            }
            e.Graphics.DrawLine(
                DarkColors.GreySelectionPen,
                e.CellBounds.X,
                e.CellBounds.Y + e.CellBounds.Height - 1,
                e.CellBounds.X + e.CellBounds.Width - 1,
                e.CellBounds.Y + e.CellBounds.Height - 1);

            if (_mouseHere && mouseOver)
            {
                SolidBrush b = _mouseDownOnHeader == e.ColumnIndex
                    ? DarkColors.Fen_DGVColumnHeaderPressedBrush
                    : DarkColors.Fen_DGVColumnHeaderHighlightBrush;
                e.Graphics.FillRectangle(b, selectionRect);
            }

            // The classic-themed bounds are complicated and difficult to discern, so we're just using
            // measured constants here, which match classic mode in our particular case.
            Rectangle textRect = e.CellBounds with
            {
                X = e.CellBounds.X + (displayIndex == 0 ? 6 : 4),
                Width = e.CellBounds.Width - (displayIndex == 0 ? 10 : 6),
            };

            if (e is { Value: string headerText, CellStyle: { } cellStyle })
            {
                TextFormatFlags textFormatFlags =
                    ControlUtils.GetTextAlignmentFlags(cellStyle.Alignment) |
                    TextFormatFlags.NoPrefix |
                    TextFormatFlags.NoClipping |
                    TextFormatFlags.EndEllipsis;

                TextRenderer.DrawText(
                    e.Graphics,
                    headerText,
                    cellStyle.Font,
                    textRect,
                    DarkColors.Fen_DarkForeground,
                    textFormatFlags);

                int textLength = TextRenderer.MeasureText(
                    e.Graphics,
                    headerText,
                    cellStyle.Font,
                    new Size(int.MaxValue, int.MaxValue),
                    textFormatFlags
                ).Width;

                if (e.ColumnIndex == (int)CurrentSortedColumn &&
                    textLength < e.CellBounds.Width - 24)
                {
                    Direction direction = CurrentSortDirection == SortDirection.Ascending
                        ? Direction.Up
                        : Direction.Down;

                    Images.PaintArrow9x5(
                        g: e.Graphics,
                        direction: direction,
                        area: new Rectangle(e.CellBounds.Right - 17, 2, 17, e.CellBounds.Height),
                        controlEnabled: Enabled
                    );
                }
            }

            e.Handled = true;
        }

        #endregion
    }

    #endregion

    // Cancel column resize operations if we lose focus. Otherwise, we end up still in drag mode with the
    // mouse up and another window in the foreground, which looks annoying to me, so yeah.
    protected override void OnLeave(EventArgs e)
    {
        CancelColumnResize();
        base.OnLeave(e);
    }

    #endregion
}

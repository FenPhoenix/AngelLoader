using System.Windows.Forms;

namespace AngelLoader.Forms;

public static class FormsPolyfill
{
    extension(ToolStripItemCollection collection)
    {
        /// <inheritdoc cref="ToolStripItemCollection.AddRange"/>
        public void AddRange(params ToolStripItem[] items) => collection.AddRange(items);
    }

    extension(ComboBox.ObjectCollection collection)
    {
        /// <inheritdoc cref="ComboBox.ObjectCollection.AddRange"/>
        public void AddRange(params object[] items) => collection.AddRange(items);
    }
}

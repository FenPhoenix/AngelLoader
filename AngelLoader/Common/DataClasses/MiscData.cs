#define FenGen_TypeSource

using static AL_Common.FenGenAttributes;

namespace AngelLoader.DataClasses;

[FenGenEnumCount]
[FenGenEnumumeratedArray]
internal enum NewDarkArgument
{
    force_windowed,
    new_mantle,
    legacy_32bit_txtpal,
    postprocess,
    enable_subtitles,
}

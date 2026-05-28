namespace OutlookInspiredDemo.Blazor.Server.Utils;
public static class ImageHelper {
    public static string ToBase64Image(byte[] bytes) => bytes == null ? "" : $"data:{FileType(bytes)};base64,{Convert.ToBase64String(bytes)}";
    private static string FileType(byte[] value)
        => value switch {
            { Length: > 0 } when IsMaskMatch(value, 0, 77, 77) || IsMaskMatch(value, 0, 73, 73) => "tiff",
            { Length: > 0 } when IsMaskMatch(value, 1, 80, 78, 71) => "png",
            { Length: > 0 } when IsMaskMatch(value, 0, 71, 73, 70, 56) => "gif",
            { Length: > 0 } when IsMaskMatch(value, 0, 255, 216) => "jpeg",
            { Length: > 0 } when IsMaskMatch(value, 0, 66, 77) => "bmp",
            _ => ""
        };
    private static bool IsMaskMatch(byte[] byteArray, int offset, params byte[] mask)
        => byteArray != null && byteArray.Length >= offset + mask.Length &&
           !mask.Where((t, i) => byteArray[offset + i] != t).Any();
}

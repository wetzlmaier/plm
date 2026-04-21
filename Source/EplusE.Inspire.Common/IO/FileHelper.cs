namespace EplusE.Inspire.Common.IO
{
    public static class FileHelper
    {
        private static readonly string[] _imageFileTypes;

        static FileHelper()
        {
            _imageFileTypes=new string[] {".jpg", ".bmp", "jpeg", "png", "gif"};
        }

        public static string[] ImageFileTypes
        {
            get
            {
                return _imageFileTypes;
            }
        }
    }
}

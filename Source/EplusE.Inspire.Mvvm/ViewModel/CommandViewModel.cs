using System;
using System.Drawing;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using EplusE.Inspire.Common.Drawing;
using EplusE.Inspire.Common.Windows.Media.Imaging;

namespace EplusE.Inspire.Mvvm.ViewModel
{
    /// <summary>
    /// Represents an actionable item displayed by a View.
    /// </summary>
    public class CommandViewModel : ViewModelBase, ICommandViewModel
    {
        private readonly ImageSource _image16X16;
        private readonly ImageSource _image32X32;
        private readonly ImageSource _image64X64;
        private ImageSize _imageSize;
        private ImageSource _imageSource;
        private ICommand _command;
        private KeyGesture _shortcut;

        public CommandViewModel(string displayName, string toolTip, ICommand command, Bitmap image16X16, Bitmap image32X32, Bitmap image64X64) :
            this(displayName, toolTip, command, null, image16X16, image32X32, image64X64)
        {
        }

        public CommandViewModel(string displayName, string toolTip, ICommand command, ImageSource image16X16, ImageSource image32X32, ImageSource image64X64)
            : this(displayName, toolTip, command, null, image16X16, image32X32, image64X64)
        {

        }

        public CommandViewModel(string displayName, ICommand command)
            : this(displayName, command, null)
        {
        }

        public CommandViewModel(string displayName, string toolTip, ICommand command)
            : this(displayName, toolTip, command, null)
        {
        }

        public CommandViewModel(string displayName, string toolTip, ICommand command, KeyGesture shortcut, Bitmap image16X16, Bitmap image32X32, Bitmap image64X64) :
            this(displayName, toolTip, command, shortcut, BitmapSourceHelper.LoadBitmap(image16X16), BitmapSourceHelper.LoadBitmap(image32X32), BitmapSourceHelper.LoadBitmap(image64X64))
        {
            TextVisibility = Visibility.Visible;
        }

        public CommandViewModel(string displayName, string toolTip, ICommand command, KeyGesture shortcut, ImageSource image16X16, ImageSource image32X32, ImageSource image64X64)
            : this(displayName, toolTip, command, shortcut)
        {
            _image16X16 = image16X16;
            _image32X32 = image32X32;
            _image64X64 = image64X64;
            ImageSize = ImageSize.Size32X32;
        }

        public CommandViewModel(string displayName, ICommand command, KeyGesture shortcut)
            : this(displayName, displayName, command, shortcut)
        {
        }

        public CommandViewModel(string displayName, string toolTip, ICommand command, KeyGesture shortcut)
            : base(displayName)
        {
            if (command == null)
                throw new ArgumentNullException("command");

            ToolTip = toolTip;
            Command = command;
            Shortcut = shortcut;
        }
        
        public string ToolTip { get; private set; }

        public Visibility TextVisibility { get; set; }

        public ICommand Command
        {
            get
            {
                return _command;
            }
            set
            {
                if (_command == value)
                    return;

                _command = value;
                RaisePropertyChanged(() => Command);
            }
        }

        public KeyGesture Shortcut
        {
            get
            {
                return _shortcut;
            }
            set
            {
                if (_shortcut == value)
                    return;

                _shortcut = value;
                RaisePropertyChanged(() => Shortcut);
            }
        }

        public ImageSource ImageSource
        {
            get
            {
                return _imageSource;
            }
            set
            {
                if (_imageSource == value)
                    return;

                _imageSource = value;
                RaisePropertyChanged(() => ImageSource);
            }
        }

        public ImageSize ImageSize
        {
            get
            {
                return _imageSize;
            }
            set
            {
                if (_imageSize == value)
                    return;

                _imageSize = value;

                switch (ImageSize)
                {
                    case ImageSize.Size16X16:
                        ImageSource = _image16X16;
                        break;
                    case ImageSize.Size32X32:
                        ImageSource = _image32X32;
                        break;
                    case ImageSize.Size64X64:
                        ImageSource = _image64X64;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                RaisePropertyChanged(() => ImageSize);
            }
        }
    }
}

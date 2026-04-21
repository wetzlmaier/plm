using System.Windows.Input;
using System.Windows.Media;
using EplusE.Inspire.Mvvm.ViewModel;
using GalaSoft.MvvmLight.Command;

namespace EplusE.Inspire.Controls
{
    public static class CommonCommands
    {
        public static ICommandViewModel CreatePictureCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_PictureDisplayName, Properties.Resources.CommonCommands_PictureToolTip, command,
                Properties.Resources.Picture_16x16, Properties.Resources.Picture_32x32, Properties.Resources.Picture_64x64);
        }

        public static ICommandViewModel CreatePlayCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_PlayDisplayName, Properties.Resources.CommonCommands_PlayToolTip, command,
                Properties.Resources.Play_16x16, Properties.Resources.Play_32x32, Properties.Resources.Play_64x64);
        }

        public static ICommandViewModel CreatePauseCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_PauseDisplayName, Properties.Resources.CommonCommands_PauseToolTip, command,
                Properties.Resources.Pause_16x16, Properties.Resources.Pause_32x32, Properties.Resources.Pause_64x64);
        }

        public static ICommandViewModel CreateStopCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_StopDisplayName, Properties.Resources.CommonCommands_StopToolTip, command,
                Properties.Resources.Stop_16x16, Properties.Resources.Stop_32x32, Properties.Resources.Stop_64x64);
        }

        public static ICommandViewModel CreateFirstCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_FirstDisplayName, Properties.Resources.CommonCommands_FirstToolTip, command,
                Properties.Resources.First_16x16, Properties.Resources.First_32x32, Properties.Resources.First_64x64);
        }

        public static ICommandViewModel CreateLastCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_LastDisplayName, Properties.Resources.CommonCommands_LastToolTip, command,
                Properties.Resources.Last_16x16, Properties.Resources.Last_32x32, Properties.Resources.Last_64x64);
        }

        public static ICommandViewModel CreatePreviousCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_PreviousDisplayName, Properties.Resources.CommonCommands_PreviousToolTip, command,
                Properties.Resources.Previous_16x16, Properties.Resources.Previous_32x32, Properties.Resources.Previous_64x64);
        }

        public static ICommandViewModel CreateNextCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_NextDisplayName, Properties.Resources.CommonCommands_NextToolTip, command,
                Properties.Resources.Next_16x16, Properties.Resources.Next_32x32, Properties.Resources.Next_64x64);
        }

        public static ICommandViewModel CreateAddNewCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_AddNewDisplayName, Properties.Resources.CommonCommands_AddNewToolTip, command,
               CommonShortcuts.CreateAddNewShortcut(), Properties.Resources.AddNew_16x16, Properties.Resources.AddNew_32x32, Properties.Resources.AddNew_64x64);
        }

        public static ICommandViewModel CreateDeleteCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_DeleteDisplayName, Properties.Resources.CommonCommands_DeleteToolTip, command,
                CommonShortcuts.CreateDeleteShortcut(), Properties.Resources.Delete_16x16, Properties.Resources.Delete_32x32, Properties.Resources.Delete_64x64);
        }

        public static ICommandViewModel CreateCalendarCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_CalendarDisplayName, Properties.Resources.CommonCommands_CalendarToolTip, command,
                Properties.Resources.Calendar_16x16, Properties.Resources.Calendar_32x32, Properties.Resources.Calendar_64x64);
        }

        public static ICommandViewModel CreateOkCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_OkDisplayName, Properties.Resources.CommonCommands_OkToolTip, command,
                CommonShortcuts.CreateOkShortcut(), Properties.Resources.Ok_16x16, Properties.Resources.Ok_32x32, Properties.Resources.Ok_64x64);
        }

        public static ICommandViewModel CreateCancelCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_CancelDisplayName, Properties.Resources.CommonCommands_CancelToolTip, command,
                CommonShortcuts.CreateCancelShortcut(), Properties.Resources.Cancel_16x16, Properties.Resources.Cancel_32x32, Properties.Resources.Cancel_64x64);
        }

        public static ICommandViewModel CreateFavoritesCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_FavoritesDisplayName, Properties.Resources.CommonCommands_FavoritesToolTip, command,
                Properties.Resources.Favorites_16x16, Properties.Resources.Favorites_32x32, Properties.Resources.Favorites_64x64);
        }

        public static ICommandViewModel CreateEditCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_EditDisplayName, Properties.Resources.CommonCommands_EditToolTip, command,
                CommonShortcuts.CreateEditShortcut(), Properties.Resources.Edit_16x16, Properties.Resources.Edit_32x32, Properties.Resources.Edit_64x64);
        }

        public static ICommandViewModel CreateRenameCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_RenameDisplayName, Properties.Resources.CommonCommands_RenameToolTip, command,
                CommonShortcuts.CreateRenameShortcut(), Properties.Resources.Rename_16x16, Properties.Resources.Rename_32x32, Properties.Resources.Rename_64x64);
        }

        public static ICommandViewModel CreateRedoCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_RedoDisplayName, Properties.Resources.CommonCommands_RedoToolTip, command,
                CommonShortcuts.CreateRedoShortcut(), Properties.Resources.Redo_16x16, Properties.Resources.Redo_32x32, Properties.Resources.Redo_64x64);
        }

        public static ICommandViewModel CreateUndoCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_UndoDisplayName, Properties.Resources.CommonCommands_UndoToolTip, command,
                CommonShortcuts.CreateUndoShortcut(), Properties.Resources.Undo_16x16, Properties.Resources.Undo_32x32, Properties.Resources.Undo_64x64);
        }

        public static ICommandViewModel CreateRefreshCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_RefreshDisplayName, Properties.Resources.CommonCommands_RefreshToolTip, command,
                CommonShortcuts.CreateRefreshShortcut(), Properties.Resources.Refresh_16x16, Properties.Resources.Refresh_32x32, Properties.Resources.Refresh_64x64);
        }

        public static ICommandViewModel CreateZoomInCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_ZoomInDisplayName, Properties.Resources.CommonCommands_ZoomInToolTip, command,
                CommonShortcuts.CreateZoomInShortcut(), Properties.Resources.ZoomIn_16x16, Properties.Resources.ZoomIn_32x32, Properties.Resources.ZoomIn_64x64);
        }

        public static ICommandViewModel CreateZoomOutCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_ZoomOutDisplayName, Properties.Resources.CommonCommands_ZoomOutToolTip, command,
                CommonShortcuts.CreateZoomOutShortcut(), Properties.Resources.ZoomOut_16x16, Properties.Resources.ZoomOut_32x32, Properties.Resources.ZoomOut_64x64);
        }

        public static ICommandViewModel CreateCopyCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_CopyDisplayName, Properties.Resources.CommonCommands_CopyToolTip, command,
                CommonShortcuts.CreateCopyShortcut(), Properties.Resources.Copy_16x16, Properties.Resources.Copy_32x32, Properties.Resources.Copy_64x64);
        }

        public static ICommandViewModel CreateCutCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_CutDisplayName, Properties.Resources.CommonCommands_CutToolTip, command,
                CommonShortcuts.CreateCutShortcut(), Properties.Resources.Cut_16x16, Properties.Resources.Cut_32x32, Properties.Resources.Cut_64x64);
        }

        public static ICommandViewModel CreatePasteCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_PasteDisplayName, Properties.Resources.CommonCommands_PasteToolTip, command,
                CommonShortcuts.CreatePasteShortcut(), Properties.Resources.Paste_16x16, Properties.Resources.Paste_32x32, Properties.Resources.Paste_64x64);
        }

        public static ICommandViewModel CreateFindCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_FindDisplayName, Properties.Resources.CommonCommands_FindToolTip, command,
                CommonShortcuts.CreateFindShortcut(), Properties.Resources.Find_16x16, Properties.Resources.Find_32x32, Properties.Resources.Find_64x64);
        }

        public static ICommandViewModel CreateSearchCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_SearchDisplayName, Properties.Resources.CommonCommands_SearchToolTip, command,
                CommonShortcuts.CreateSearchShortcut(), Properties.Resources.Search_16x16, Properties.Resources.Search_32x32, Properties.Resources.Search_64x64);
        }

        public static ICommandViewModel CreateFolderCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_FolderDisplayName, Properties.Resources.CommonCommands_FolderToolTip, command,
                Properties.Resources.Folder_16x16, Properties.Resources.Folder_32x32, Properties.Resources.Folder_64x64);
        }

        public static ICommandViewModel CreateForwardMailCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_ForwardMailDisplayName, Properties.Resources.CommonCommands_ForwardMailToolTip, command,
                CommonShortcuts.CreateForwardMailShortcut(), Properties.Resources.ForwardMail_16x16, Properties.Resources.ForwardMail_32x32, Properties.Resources.ForwardMail_64x64);
        }

        public static ICommandViewModel CreateSendMailCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_SendMailDisplayName, Properties.Resources.CommonCommands_SendMailToolTip, command,
                Properties.Resources.SendMail_16x16, Properties.Resources.SendMail_32x32, Properties.Resources.SendMail_64x64);
        }

        public static ICommandViewModel CreateNewMailCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_NewMailDisplayName, Properties.Resources.CommonCommands_NewMailToolTip, command,
                CommonShortcuts.CreateNewMailShortcut(), Properties.Resources.NewMail_16x16, Properties.Resources.NewMail_32x32, Properties.Resources.NewMail_64x64);
        }

        public static ICommandViewModel CreateUploadCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_UploadDisplayName, Properties.Resources.CommonCommands_UploadToolTip, command,
                Properties.Resources.Upload_16x16, Properties.Resources.Upload_32x32, Properties.Resources.Upload_64x64);
        }

        public static ICommandViewModel CreateDownloadCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_DownloadDisplayName, Properties.Resources.CommonCommands_DownloadToolTip, command,
                Properties.Resources.Download_16x16, Properties.Resources.Download_32x32, Properties.Resources.Download_64x64);
        }

        public static ICommandViewModel CreateInternetCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_InternetDisplayName, Properties.Resources.CommonCommands_InternetToolTip, command,
                Properties.Resources.Internet_16x16, Properties.Resources.Internet_32x32, Properties.Resources.Internet_64x64);
        }

        public static ICommandViewModel CreateHelpCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_HelpDisplayName, Properties.Resources.CommonCommands_HelpToolTip, command,
                CommonShortcuts.CreateHelpShortcut(), Properties.Resources.Help_16x16, Properties.Resources.Help_32x32, Properties.Resources.Help_64x64);
        }

        public static ICommandViewModel CreateInformationCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_InformationDisplayName, Properties.Resources.CommonCommands_InformationToolTip, command,
                Properties.Resources.Information_16x16, Properties.Resources.Information_32x32, Properties.Resources.Information_64x64);
        }

        public static ICommandViewModel CreateLoginCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_LoginDisplayName, Properties.Resources.CommonCommands_LoginToolTip, command,
                Properties.Resources.Login_16x16, Properties.Resources.Login_32x32, Properties.Resources.Login_64x64);
        }

        public static ICommandViewModel CreateLogoutCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_LogoutDisplayName, Properties.Resources.CommonCommands_LogoutToolTip, command,
                Properties.Resources.Logout_16x16, Properties.Resources.Logout_32x32, Properties.Resources.Logout_64x64);
        }

        public static ICommandViewModel CreateNavigateBackCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_NavigateBackDisplayName, Properties.Resources.CommonCommands_NavigateBackToolTip, command,
                Properties.Resources.NavigateBack_16x16, Properties.Resources.NavigateBack_32x32, Properties.Resources.NavigateBack_64x64);
        }

        public static ICommandViewModel CreateNavigateForwardCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_NavigateForwardDisplayName, Properties.Resources.CommonCommands_NavigateForwardToolTip, command,
                Properties.Resources.NavigateForward_16x16, Properties.Resources.NavigateForward_32x32, Properties.Resources.NavigateForward_64x64);
        }

        public static ICommandViewModel CreateNewCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_NewDisplayName, Properties.Resources.CommonCommands_NewToolTip, command,
                CommonShortcuts.CreateNewShortcut(), Properties.Resources.New_16x16, Properties.Resources.New_32x32, Properties.Resources.New_64x64);
        }

        public static ICommandViewModel CreateOpenCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_OpenDisplayName, Properties.Resources.CommonCommands_OpenToolTip, command,
                CommonShortcuts.CreateOpenShortcut(), Properties.Resources.Open_16x16, Properties.Resources.Open_32x32, Properties.Resources.Open_64x64);
        }

        public static ICommandViewModel CreateSaveCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_SaveDisplayName, Properties.Resources.CommonCommands_SaveToolTip, command,
                CommonShortcuts.CreateSaveShortcut(), Properties.Resources.Save_16x16, Properties.Resources.Save_32x32, Properties.Resources.Save_64x64);
        }

        public static ICommandViewModel CreatePreviewCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_PreviewDisplayName, Properties.Resources.CommonCommands_PreviewToolTip, command,
                CommonShortcuts.CreatePreviewShortcut(), Properties.Resources.Preview_16x16, Properties.Resources.Preview_32x32, Properties.Resources.Preview_64x64);
        }

        public static ICommandViewModel CreatePrintCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_PrintDisplayName, Properties.Resources.CommonCommands_PrintToolTip, command,
                CommonShortcuts.CreatePrintShortcut(), Properties.Resources.Print_16x16, Properties.Resources.Print_32x32, Properties.Resources.Print_64x64);
        }

        public static ICommandViewModel CreatePropertiesCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_PropertiesDisplayName, Properties.Resources.CommonCommands_PropertiesToolTip, command,
                CommonShortcuts.CreatePropertiesShortcut(), Properties.Resources.Properties_16x16, Properties.Resources.Properties_32x32, Properties.Resources.Properties_64x64);
        }

        public static ICommandViewModel CreateSettingsCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_SettingsDisplayName, Properties.Resources.CommonCommands_SettingsToolTip, command,
                Properties.Resources.Settings_16x16, Properties.Resources.Settings_32x32, Properties.Resources.Settings_64x64);
        }

        public static ICommandViewModel CreateSynchronizeCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_SynchronizeDisplayName, Properties.Resources.CommonCommands_SynchronizeToolTip, command,
                Properties.Resources.Synchronize_16x16, Properties.Resources.Synchronize_32x32, Properties.Resources.Synchronize_64x64);
        }

        public static ICommandViewModel CreateSeparatorCommand()
        {
            return new CommandViewModel("", "", new RelayCommand(DoNothing), (ImageSource)null, null, null);
        }

        private static void DoNothing()
        {
        }

        public static ICommandViewModel CreateTableCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_TableDisplayName, Properties.Resources.CommonCommands_TableToolTip, command,
                Properties.Resources.Table_16x16, Properties.Resources.Table_32x32, null);
        }

        public static ICommandViewModel CreateLineCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_LineDisplayName, Properties.Resources.CommonCommands_LineToolTip, command,
                Properties.Resources.Line_16x16, Properties.Resources.Line_32x32, null);
        }

        public static ICommandViewModel CreateNumberingCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_NumberingDisplayName, Properties.Resources.CommonCommands_NumberingToolTip, command,
                CommonShortcuts.CreateNumberingShortcut(), Properties.Resources.Numbering_16x16, null, null);
        }

        public static ICommandViewModel CreateBulletsCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_BulletsDisplayName, Properties.Resources.CommonCommands_BulletsToolTip, command,
                CommonShortcuts.CreateBulletsShortcut(), Properties.Resources.Bullets_16x16, null, null);
        }

        public static ICommandViewModel CreateInsertRowBelowCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_InsertRowBelowDisplayName, Properties.Resources.CommonCommands_InsertRowBelowToolTip, command,
                Properties.Resources.InsertRowBelow_16x16, null, null);
        }

        public static ICommandViewModel CreateInsertRowAboveCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_InsertRowAboveDisplayName, Properties.Resources.CommonCommands_InsertRowAboveToolTip, command,
                Properties.Resources.InsertRowAbove_16x16, null, null);
        }

        public static ICommandViewModel CreateInsertColumnLeftCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_InsertColumnLeftDisplayName, Properties.Resources.CommonCommands_InsertColumnLeftToolTip, command,
                Properties.Resources.InsertColumnLeft_16x16, null, null);
        }

        public static ICommandViewModel CreateInsertColumnRightCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_InsertColumnRightDisplayName, Properties.Resources.CommonCommands_InsertColumnRightToolTip, command,
                Properties.Resources.InsertColumnLeft_16x16, null, null);
        }

        public static ICommandViewModel CreateDeleteRowCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_DeleteRowDisplayName, Properties.Resources.CommonCommands_DeleteRowToolTip, command,
                Properties.Resources.DeleteRow_16x16, null, null);
        }

        public static ICommandViewModel CreateDeleteColumnCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_DeleteColumnDisplayName, Properties.Resources.CommonCommands_DeleteColumnToolTip, command,
                Properties.Resources.DeleteColumn_16x16, null, null);
        }

        public static ICommandViewModel CreateDeleteTableCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_DeleteTableDisplayName, Properties.Resources.CommonCommands_DeleteTableToolTip, command,
                Properties.Resources.DeleteTable_16x16, null, null);
        }

        public static ICommandViewModel CreateAddCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_AddDisplayName, Properties.Resources.CommonCommands_AddToolTip, command,
                Properties.Resources.Add_16x16, Properties.Resources.Add_32x32, Properties.Resources.Add_64x64);
        }

        public static ICommandViewModel CreateAddAllCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_AddAllDisplayName, Properties.Resources.CommonCommands_AddAllToolTip, command,
                Properties.Resources.AddAll_16x16, Properties.Resources.AddAll_32x32, Properties.Resources.AddAll_64x64);
        }

        public static ICommandViewModel CreateRemoveCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_RemoveDisplayName, Properties.Resources.CommonCommands_RemoveToolTip, command,
                Properties.Resources.Remove_16x16, Properties.Resources.Remove_32x32, Properties.Resources.Remove_64x64);
        }

        public static ICommandViewModel CreateRemoveAllCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_RemoveAllDisplayName, Properties.Resources.CommonCommands_RemoveAllToolTip, command,
                Properties.Resources.RemoveAll_16x16, Properties.Resources.RemoveAll_32x32, Properties.Resources.RemoveAll_64x64);
        }

        public static ICommandViewModel CreateMoveBottomCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_MoveBottomDisplayName, Properties.Resources.CommonCommands_MoveBottomToolTip, command,
                Properties.Resources.MoveBottom_16x16, Properties.Resources.MoveBottom_32x32, Properties.Resources.MoveBottom_64x64);
        }

        public static ICommandViewModel CreateMoveTopCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_MoveTopDisplayName, Properties.Resources.CommonCommands_MoveTopToolTip, command,
                Properties.Resources.MoveTop_16x16, Properties.Resources.MoveTop_32x32, Properties.Resources.MoveTop_64x64);
        }

        public static ICommandViewModel CreateMoveUpCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_MoveUpDisplayName, Properties.Resources.CommonCommands_MoveUpToolTip, command,
                CommonShortcuts.CreateMoveUpShortcut(), Properties.Resources.MoveUp_16x16, Properties.Resources.MoveUp_32x32, Properties.Resources.MoveUp_64x64);
        }

        public static ICommandViewModel CreateMoveDownCommand(ICommand command)
        {
            return new CommandViewModel(Properties.Resources.CommonCommands_MoveDownDisplayName, Properties.Resources.CommonCommands_MoveDownToolTip, command,
                CommonShortcuts.CreateMoveDownShortcut(), Properties.Resources.MoveDown_16x16, Properties.Resources.MoveDown_32x32, Properties.Resources.MoveDown_64x64);
        }
    }
}

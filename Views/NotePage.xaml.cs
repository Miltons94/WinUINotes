using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;

using WinUINotes.Models;

namespace WinUINotes.Views
{
    public sealed partial class NotePage : Page
    {
        private Note? noteModel;
        public NotePage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if(e.Parameter is Note note)
            {
                noteModel = note;
                NoteEditor.Text = noteModel.Text;
            }
            else 
            {
                noteModel = new Note();
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (noteModel is not null)
            {
                await noteModel.SaveAsync();

                //show success message
                var dialog = new ContentDialog
                {
                    Title = "Info",
                    Content = "Note added successfully ✅",
                    CloseButtonText = "Ok",
                    DefaultButton = ContentDialogButton.Close,
                    XamlRoot = this.Content.XamlRoot
                };

                await dialog.ShowAsync();
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if(noteModel is not null)
            {
                //delete the note
                await noteModel.DeleteAsync();
                var dialog = new ContentDialog
                {
                    Title = "Info",
                    Content = "Note deleted successfully",
                    CloseButtonText = "Done",
                    DefaultButton = ContentDialogButton.Close,
                    XamlRoot = this.Content.XamlRoot
                };

                await dialog.ShowAsync();
            }
            //return to AllNotes page
            if(Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Windows.Storage;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinUINotes.Models
{
    
    public class AllNotes
    {
        public ObservableCollection<Note> Notes = new ObservableCollection<Note>();
        
        public AllNotes()
        {
            LoadNotesAsync();
        }
        public async void LoadNotesAsync()
        {
            Notes.Clear();
            //get the local folder where notes are stored
            var storageFolder = ApplicationData.Current.LocalFolder;
            await GetFilesInFolderAsync(storageFolder);
        }

        //method to get all note files in the local folder and load them into the Notes collection
        private async Task GetFilesInFolderAsync(StorageFolder folder)
        {
            //Each StorageItem can either be a file or a folder
            IReadOnlyList<IStorageItem> items = await folder.GetItemsAsync();
            foreach(IStorageItem item in items)
            {
                if(item is StorageFolder subFolder)
                {
                    //recursively get the files in the subfolder
                    await GetFilesInFolderAsync(subFolder);
                }
                else if(item is StorageFile file)
                {
                    var note = new Note
                    {
                        FileName = file.Name,
                        Text = await FileIO.ReadTextAsync(file),
                        Date = file.DateCreated.DateTime,
                    };
                    //add the note to the collection
                    Notes.Add(note);
                }
            }
        }
    }
}

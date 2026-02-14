using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

namespace WinUINotes.Models
{
    public class Note
    {
        private  readonly StorageFolder storageFolder = ApplicationData.Current.LocalFolder;
        public string FileName { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;    
        public DateTime Date { get; set; } = DateTime.Now;

        public Note()
        {
            FileName = $"note_{DateTime.Now.ToBinary()}.txt";
        }

        //method to save the note
        public async Task SaveAsync()
        {
            StorageFile noteFile = (StorageFile)await storageFolder.TryGetItemAsync(FileName);
            noteFile ??= await storageFolder.CreateFileAsync(FileName, CreationCollisionOption.ReplaceExisting);
            await FileIO.WriteTextAsync(noteFile, Text);
        }

        //method to delete the note
        public async Task DeleteAsync()
        {
            StorageFile? noteFile = (StorageFile)await storageFolder.TryGetItemAsync(FileName);
            //delete if exists
            if(noteFile is not null)
            {
                await noteFile.DeleteAsync();
            }
        }
    }
}

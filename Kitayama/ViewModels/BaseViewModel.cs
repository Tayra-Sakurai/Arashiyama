using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kitayama.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kitayama.ViewModels
{
    public partial class BaseViewModel<TClass> : ObservableObject
        where TClass : class
    {
        protected KitayamaContext context;

        [ObservableProperty]
        private ObservableCollection<TClass> entries;

        public BaseViewModel(KitayamaContext context)
        {
            this.context = context;
            Entries = [];
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public virtual async Task LoadAsync()
        {
            Entries.Clear();

            await foreach (var entry in context.Set<TClass>().AsAsyncEnumerable())
                Entries.Add(entry);
        }
    }
}

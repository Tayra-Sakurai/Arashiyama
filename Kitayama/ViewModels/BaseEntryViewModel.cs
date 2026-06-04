using CommunityToolkit.Mvvm.ComponentModel;
using Kitayama.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kitayama.ViewModels
{
    public partial class BaseEntryViewModel<TEntry> : ObservableValidator 
        where TEntry : class
    {
        protected KitayamaContext context;

        public BaseEntryViewModel(KitayamaContext context)
        {
            this.context = context;
        }

        protected virtual async Task InitializeForExistingValue(TEntry entry)
        {

        }
    }
}

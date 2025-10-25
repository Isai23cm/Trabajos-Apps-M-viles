using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using MVVM_AISH.MVVM.Views;

namespace MVVM_AISH.MVVM.ViewModels
{
    public class ComandosViewModel
    {
        public ICommand ClickMeCommand { get; }

        public ICommand SearchCommand { get; }

        public string SearchData { get; set; }



        public ComandosViewModel()
        {
            ClickMeCommand = new Command(() =>
            {
                App.Current.MainPage.DisplayAlert("Alert", "Button Clicked!", "OK");
            });
            SearchCommand = new Command(() =>
            {
                var data = SearchData;
            });
        }

        private void alert()
        {

        }
    }
}

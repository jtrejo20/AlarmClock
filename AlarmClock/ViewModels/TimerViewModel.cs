using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AlarmClock.ViewModels
{
    public class TimerViewModel : NotificationObject 
    {
        private int _timeElapsed;


        public TimerViewModel()
        {
            _timeElapsed = 0;
        }

        public string TimeElapsed
        {
            get => _timeElapsed.ToString();
            set
            {
                if (_timeElapsed != int.Parse(value))
                {
                    _timeElapsed = int.Parse(value);
                    RaisePropertyChanged(nameof(TimeElapsed));
                }
            }
        }

        
    }
}

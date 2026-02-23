using WpfUtil;

namespace WpfBase
{
    public class MainWindowContext : NotifyPropertyChangedBase
    {
        private int _val = 3;
        public int Val
        {
            get => _val;
            set
            {
                SetProperty<int>(ref _val, value);
            }
        }
    }
}

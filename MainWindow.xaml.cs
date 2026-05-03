using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace garbage_collection
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }



        //Method to get garbage collection memory.
        private void display_memorycollected()
        {
            //Creating an instance for the object building function class.
            object current_gen = new object ();

            //Getting the generation automatically.
            GC.GetGeneration(current_gen);

            //Displaying the total memory that is at any memory found.
            display_memory.Text = ""+ GC.GetTotalMemory(false);
        }
    }
}
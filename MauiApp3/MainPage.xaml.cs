namespace MauiApp3
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCheckGradeClicked(object sender, EventArgs e)
        {
           if(!int.TryParse(GradeEntry.Text, out int grade))
            {
                ResultLabel.Text = "Wpisz poprawna liczbe: ";
                return;
            }
            string message = grade switch
            {
                6 => "celujacy",
                5 => "bardzo dobry",
                4 => "dobry",
                3 => "dostateczny",
                2 => "dopuszczajacy",
                1 => "niedopuszczajacy",
                _ => "ocena spoza zakresu 1-6"
            };

           ResultLabel.Text = message;
        }
    }
}

namespace AppEdad
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnVerificarEdadClicked(object? sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(EdadEntry.Text))
            {
                DisplayAlert("Error", "Por favor, ingresa tu edad.", "OK");
                return;
            }

            if(int.TryParse(EdadEntry.Text, out int edad))
            {
                if(edad >= 18)
                {
                    ResultadoLabel.Text = "Eres mayor de edad.";
                }
                else
                {
                    ResultadoLabel.Text = "No eres mayor de edad.";
                }
            }
            else
            {
                DisplayAlert("Error", "Por favor, ingresa un número válido.", "OK");
            }
        }
    }
}

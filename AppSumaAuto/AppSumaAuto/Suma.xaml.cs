namespace AppSumaAuto;

public partial class Suma : ContentPage
{
	public Suma()
	{
		InitializeComponent();
	}

    private async void btnSumar_Clicked(object sender, EventArgs e)
    {
        // 1. Validar que los campos no estén vacíos
        if (string.IsNullOrWhiteSpace(entry1.Text) || string.IsNullOrWhiteSpace(entry2.Text))
        {
            await DisplayAlertAsync("Campos vacíos", "Por favor, ingresa ambos números.", "OK");
            return;
        }

        // 2. Validar que sean números válidos y realizar la suma
        if (double.TryParse(entry1.Text, out double num1) && double.TryParse(entry2.Text, out double num2))
        {
            double suma = num1 + num2;
            entry3.Text = $"Resultado: {suma}";
        }
        else
        {
            await DisplayAlertAsync("Formato incorrecto", "Por favor, ingresa solo números válidos.", "OK");
        }
    }
}
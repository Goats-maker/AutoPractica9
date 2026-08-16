namespace DiferenciaEdadAuto;

public partial class Resta : ContentPage
{
	public Resta()
	{
		InitializeComponent();
	}

    private async void btnCalcular_Clicked(object sender, EventArgs e)
    {
        // 1. Validar que no haya campos vacíos
        if (string.IsNullOrWhiteSpace(entryEdad1.Text) || string.IsNullOrWhiteSpace(entryEdad2.Text))
        {
            await DisplayAlertAsync("Campos vacíos", "Por favor, ingresa ambas edades.", "OK");
            return;
        }

        // 2. Validar que se hayan ingresado números enteros válidos
        if (int.TryParse(entryEdad1.Text, out int edad1) && int.TryParse(entryEdad2.Text, out int edad2))
        {
            if (edad1 < 0 || edad2 < 0)
            {
                await DisplayAlertAsync("Error", "Las edades no pueden ser números negativos.", "OK");
                return;
            }

            // 3. Obtener el valor absoluto para garantizar que la diferencia sea siempre positiva
            int diferencia = Math.Abs(edad1 - edad2);
            entryResultado.Text = $"La diferencia es de {diferencia} año(s)";
        }
        else
        {
            await DisplayAlertAsync("Formato incorrecto", "Ingresa números enteros válidos.", "OK");
        }
    }
}
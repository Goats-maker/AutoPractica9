namespace QuizIndependenciaAuto;

public partial class Quiz : ContentPage
{
	public Quiz()
	{
		InitializeComponent();
	}

    private async void btnEvaluar_Clicked(object sender, EventArgs e)
    {
        // 1. Validar que se haya respondido al menos una opción en cada pregunta
        bool resP1 = p1_a.IsChecked || p1_b.IsChecked || p1_c.IsChecked;
        bool resP2 = p2_a.IsChecked || p2_b.IsChecked || p2_c.IsChecked;
        bool resP3 = p3_a.IsChecked || p3_b.IsChecked || p3_c.IsChecked;

        if (!resP1 || !resP2 || !resP3)
        {
            await DisplayAlertAsync("Incompleto", "Por favor, responde las 3 preguntas antes de evaluar.", "OK");
            return;
        }

        // 2. Evaluar respuestas correctas
        int puntaje = 0;

        if (p1_b.IsChecked) puntaje++; // 1821
        if (p2_b.IsChecked) puntaje++; // José Matías Delgado
        if (p3_a.IsChecked) puntaje++; // 15 de septiembre

        // 3. Mostrar el puntaje obtenido
        labelResultado.Text = $"Tu puntuación: {puntaje} de 3 respuestas correctas";
    }
}
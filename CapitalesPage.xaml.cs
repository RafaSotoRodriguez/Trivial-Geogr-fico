using System.Collections.Generic;

namespace TrivialGeo;

public partial class CapitalesPage : ContentPage
{
    int aciertos = 0;
    int fallos = 0;

    Dictionary<string, string> capitales = new Dictionary<string, string>()
    {
        {"España", "Madrid"},
        {"Francia", "París"},
        {"Italia", "Roma"},
        {"Alemania", "Berlín"},
        {"Portugal", "Lisboa"},
        {"Inglaterra", "Londres"},
        {"Rusia", "Moscú"},
        {"China", "Pekín"},
        {"Japón", "Tokio"},
        {"Noruega", "Oslo"}
    };

    List<KeyValuePair<string, string>> pendientes;
    KeyValuePair<string, string> preguntaActual;

    public CapitalesPage()
    {
        InitializeComponent();
        pendientes = capitales.ToList();
        GenerarPregunta();
        LblAciertos.Text = $"Aciertos: {aciertos}";
        LblFallos.Text = $"Fallos: {fallos}";
    }

    void GenerarPregunta()
    {
        if (pendientes.Count == 0)
        {
            DisplayAlert("Fin", $"Has terminado con {aciertos} aciertos y {fallos} fallos", "Reiniciar");
            Reiniciar();
            return;
        }

        var random = new Random();
        preguntaActual = pendientes[random.Next(pendientes.Count)];
        pendientes.Remove(preguntaActual);

        LblPregunta.Text = $"¿Cuál es la capital de {preguntaActual.Key}?";

        var correcta = preguntaActual.Value;

        var incorrectas = capitales.Values
            .Where(x => x != correcta)
            .OrderBy(_ => random.Next())
            .Take(3)
            .ToList();

        var opciones = incorrectas.Append(correcta)
            .OrderBy(_ => random.Next())
            .ToList();

        BtnOpcion1.Text = opciones[0];
        BtnOpcion2.Text = opciones[1];
        BtnOpcion3.Text = opciones[2];
        BtnOpcion4.Text = opciones[3];
    }

    void OpcionesClicked(object sender, EventArgs e)
    {
        var boton = (Button)sender;
        var respuesta = boton.Text;

        if (respuesta == preguntaActual.Value)
        {
            aciertos++;
            DisplayAlert("Correcto", "Respuesta correcta", "Continuar");
        }
        else
        {
            fallos++;
            DisplayAlert("Incorrecto", $"La capital correcta es {preguntaActual.Value}", "Continuar");
        }

        LblAciertos.Text = $"Aciertos: {aciertos}";
        LblFallos.Text = $"Fallos: {fallos}";

        GenerarPregunta();
    }

    void Reiniciar()
    {
        aciertos = 0;
        fallos = 0;
        pendientes = capitales.ToList();
        LblAciertos.Text = $"Aciertos: {aciertos}";
        LblFallos.Text = $"Fallos: {fallos}";
        GenerarPregunta();
    }
}


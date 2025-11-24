using System.Collections.Generic;

namespace TrivialGeo;

public partial class PaisesPage : ContentPage
{
    int aciertos = 0;
    int fallos = 0;

    Dictionary<string, string> paises = new Dictionary<string, string>()
    {
        {"Madrid", "España"},
        {"París", "Francia"},
        {"Roma", "Italia"},
        {"Berlín", "Alemania"},
        {"Lisboa", "Portugal"},
        {"Londres", "Inglaterra"},
        {"Moscú", "Rusia"},
        {"Pekín", "China"},
        {"Tokio", "Japón"},
        {"Oslo", "Noruega"}
    };

    List<KeyValuePair<string, string>> pendientes;
    KeyValuePair<string, string> actual;

    public PaisesPage()
    {
        InitializeComponent();
        pendientes = paises.ToList();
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
        actual = pendientes[random.Next(pendientes.Count)];
        pendientes.Remove(actual);

        LblPregunta.Text = $"¿A qué país pertenece la capital {actual.Key}?";

        var correcta = actual.Value;

        var incorrectas = paises.Values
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

        if (respuesta == actual.Value)
        {
            aciertos++;
            DisplayAlert("Correcto", "Respuesta correcta", "Continuar");
        }
        else
        {
            fallos++;
            DisplayAlert("Incorrecto", $"La respuesta correcta es {actual.Value}", "Continuar");
        }

        LblAciertos.Text = $"Aciertos: {aciertos}";
        LblFallos.Text = $"Fallos: {fallos}";

        GenerarPregunta();
    }

    void Reiniciar()
    {
        aciertos = 0;
        fallos = 0;
        pendientes = paises.ToList();
        LblAciertos.Text = $"Aciertos: {aciertos}";
        LblFallos.Text = $"Fallos: {fallos}";
        GenerarPregunta();
    }
}


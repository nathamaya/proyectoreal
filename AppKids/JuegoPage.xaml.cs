using System.Collections.ObjectModel;
using System.Data;
using System.Text;
using System.Text.Json;
using System.Timers;
using OpenAI;
using OpenAI.Chat;

namespace AppKids
{

    public partial class JuegoPage : ContentPage
    {
        List<string> animalEmoji;
        Dictionary<Button, string> buttonEmojis = new();
        Button ultimoButtonClicked;
        bool esperando = false;
        int matchesEncontrados = 0;
        DateTime tiempoInicio;
        System.Timers.Timer timer;

        public JuegoPage()

        {
            InitializeComponent();
            CrearBotones();
            SetUpGame();
            IniciarTimer();
        }

        private void CrearBotones()
        {
            Grid1.Children.Clear();
            buttonEmojis.Clear();

            for (int fila = 0; fila < 4; fila++)
            {
                for (int columna = 0; columna < 4; columna++)
                {
                    Button btn = new Button
                    {
                        Text = "?",
                        FontSize = 30,
                        BackgroundColor = Color.FromArgb("#ADD8E6"),
                        TextColor = Colors.DarkBlue
                    };

                    btn.Clicked += Button_Clicked;

                    Grid1.Add(btn, columna, fila);
                }
            }
        }

        private void SetUpGame()
        {
            animalEmoji = new List<string>
            {
                "🐶", "🐶",
                "🦁", "🦁",
                "🐯", "🐯",
                "🐔", "🐔",
                "🦄", "🦄",
                "🦙", "🦙",
                "🐉", "🐉",
                "🦈", "🦈"
            };

            Random random = new();

            foreach (Button btn in Grid1.Children)
            {
                int index = random.Next(animalEmoji.Count);
                string emoji = animalEmoji[index];
                animalEmoji.RemoveAt(index);

                buttonEmojis[btn] = emoji;
                btn.Text = "?";
                btn.IsVisible = true;
                btn.IsEnabled = true;
            }

            ultimoButtonClicked = null;
            esperando = false;
            matchesEncontrados = 0;
            tiempoInicio = DateTime.Now;
        }

        private void IniciarTimer()
        {
            timer = new System.Timers.Timer(1000);
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            TimeSpan tiempo = DateTime.Now - tiempoInicio;
            MainThread.BeginInvokeOnMainThread(() =>
            {
                lblPrincipal.Text = $"Tiempo: {tiempo.Minutes:D2}:{tiempo.Seconds:D2}";
            });
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (esperando) return;

            Button btn = sender as Button;
            if (btn == null || btn.Text != "?") return;

            string emoji = buttonEmojis[btn];
            btn.Text = emoji;
            btn.IsEnabled = false;

            if (ultimoButtonClicked == null)
            {
                ultimoButtonClicked = btn;
            }
            else
            {
                esperando = true;
                await Task.Delay(500);

                if (btn.Text == ultimoButtonClicked.Text)
                {
                    // Match
                    btn.IsVisible = false;
                    ultimoButtonClicked.IsVisible = false;
                    matchesEncontrados++;
                }
                else
                {
                    // No match
                    btn.Text = "?";
                    btn.IsEnabled = true;
                    ultimoButtonClicked.Text = "?";
                    ultimoButtonClicked.IsEnabled = true;
                }

                ultimoButtonClicked = null;
                esperando = false;
            }

            if (matchesEncontrados == 8)
            {
                timer.Stop();
                TimeSpan tiempoFinal = DateTime.Now - tiempoInicio;
                await DisplayAlert("¡Juego Terminado!", $"¡Felicidades! Tiempo: {tiempoFinal.Minutes:D2}:{tiempoFinal.Seconds:D2}", "Reiniciar");
                SetUpGame();
                timer.Start();
            }
        }
    }
}
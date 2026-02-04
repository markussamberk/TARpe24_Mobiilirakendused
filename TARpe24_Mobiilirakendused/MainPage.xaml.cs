using Microsoft.Maui.Graphics.Text;

namespace TARpe24_Mobiilirakendused
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";
            SmileyFace.Rotation += 20;

            var rnd = new Random();
            var rndColor = Color.FromRgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
            BackgroundColor = rndColor;
            if (count >= 5)
            {
                CounterBtn.BackgroundColor = Colors.Red;
                CounterBtn.TextColor = Colors.White;
            }
            if (count >= 10)
            {
                SmileyFace.IsVisible = false; // Peidab pildi
                CounterLabel.Text = "Pilt kadus ära! Vajuta Reset.";
            }

            SemanticScreenReader.Announce(CounterBtn.Text);

            SmileyFace.Scale += 0.1;
            SmileyFace.Opacity -= 0.1;
            //Iga kord kui vajutan "Clicked x times" nuppu, pilt suureneb ja muudab läbipaistvamaks
        }

        private void ResetBtn_Clicked(object sender, EventArgs e)
        {
            count = 0;
            CounterBtn.Text = "Alustame uuesti!";

            SmileyFace.Rotation = 0;
            SmileyFace.IsVisible = true; // Toob pildi tagasi
            CounterLabel.Text = "Pilt on tagasi!";

            BackgroundColor = Colors.White;
            ResetBtn.ClearValue(BackgroundColorProperty);

            CounterBtn.ClearValue(BackgroundColorProperty);

            if (SmileyFace.HorizontalOptions == LayoutOptions.Start)
            {
                SmileyFace.HorizontalOptions = LayoutOptions.End;
            }
            else
            {
                SmileyFace.HorizontalOptions = LayoutOptions.Start;
            }

            SmileyFace.Opacity = 1; //Resetib läbipaistvuse default väärtuseks
        }
    }
}

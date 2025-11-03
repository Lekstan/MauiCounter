using Microsoft.Maui.Controls;
using System;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void AddCounter_Clicked(object sender, EventArgs e)
        {
            string name = NameEntry.Text;
            if (string.IsNullOrWhiteSpace(name))
                name = "Counter";

            
            var nameLabel = new Label { Text = name, FontAttributes = FontAttributes.Bold };

            
            var valueLabel = new Label { Text = "0", FontSize = 20 };

          
            var minus = new Button { Text = "-" };
            var plus = new Button { Text = "+" };

           
            minus.Clicked += (s, e2) =>
            {
                int value = int.Parse(valueLabel.Text);
                valueLabel.Text = (value - 1).ToString();
            };

            
            plus.Clicked += (s, e2) =>
            {
                int value = int.Parse(valueLabel.Text);
                valueLabel.Text = (value + 1).ToString();
            };

          
            var oneCounter = new HorizontalStackLayout
            {
                Children = { nameLabel, minus, valueLabel, plus }
            };

            
            CounterList.Children.Add(oneCounter);

           
            NameEntry.Text = string.Empty;
        }
    }
}
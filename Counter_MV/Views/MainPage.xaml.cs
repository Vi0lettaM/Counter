using System.Xml.Linq;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using Counter_MV.Models;

namespace Counter_MV.Views
{
    public partial class MainPage : ContentPage
    {
        List<Counter> counters = new List<Counter>();
        string filePath = Path.Combine(FileSystem.AppDataDirectory, "Counters.xml");

        public MainPage()
        {
            InitializeComponent();
            LoadCounters();
        }

        private async void AddNewCounterButton_Clicked(object sender, EventArgs e)
        {
            string counterName = await DisplayPromptAsync(
                "Nazwa licznika",
                "Wpisz nazwę: "
            );

            if (string.IsNullOrWhiteSpace(counterName))
                return;

            string inputValue = await DisplayPromptAsync(
                "Wartość początkowa licznika",
                "Wpisz wartość: ",
                keyboard: Keyboard.Numeric
            );

            if (inputValue == null)
                return;

            int startValue = 0;
            bool isSuccessTryParse = int.TryParse(inputValue, out startValue);
            if (!isSuccessTryParse)
            {
                await DisplayAlert("Błąd", "Podana wartość jest niepoprawna. Ustawiam wartość 0", "Ok");
            }

            string color = "Black";

            var newCounter = new Counter(counterName, startValue, color, startValue);
            counters.Add(newCounter);
            AddCounterToUI(newCounter);
            SaveCounters();
        }

        private async void ChangeColor(Counter counter, Button incrementBtn, Button decrementBtn)
        {
            string inputColor = await DisplayPromptAsync(
                "Kolor licznika",
                "Podaj kolor licznika (np. black, #FFF000)"
            );

            if (string.IsNullOrWhiteSpace(inputColor))
                return;

            try
            {
                incrementBtn.BackgroundColor = Color.Parse(inputColor);
                decrementBtn.BackgroundColor = Color.Parse(inputColor);
                counter.Color = inputColor;
                SaveCounters();
            }
            catch
            {
                await DisplayAlert("Błąd", "Niepoprawny kolor. Wpisz proszę inny", "Ok");
            }
        }

        private void AddCounterToUI(Counter counter)
        {
            var nameLabel = new Label
            {
                Text = counter.Name,
                HorizontalOptions = LayoutOptions.Center
            };

            var valueLabel = new Label
            {
                Text = counter.Value.ToString(),
                HorizontalOptions = LayoutOptions.Center
            };

            var incrementBtn = new Button { Text = "+" };
            incrementBtn.BackgroundColor = Color.Parse(counter.Color);
            incrementBtn.Clicked += (s, e) =>
            {
                counter.Value++;
                valueLabel.Text = counter.Value.ToString();
                SaveCounters();
            };

            var decrementBtn = new Button { Text = "-" };
            decrementBtn.BackgroundColor = Color.Parse(counter.Color);
            decrementBtn.Clicked += (s, e) =>
            {
                counter.Value--;
                valueLabel.Text = counter.Value.ToString();
                SaveCounters();
            };

            var resetBtn = new Button { Text = "Zresetuj" };
            resetBtn.Clicked += (s, e) =>
            {
                counter.Value = counter.StartValue;
                valueLabel.Text = counter.StartValue.ToString();
                SaveCounters();
            };

            var colorBtn = new Button { Text = "Kolor" };
            colorBtn.Clicked += async (s, e) =>
            {
                ChangeColor(counter, incrementBtn, decrementBtn);
                incrementBtn.BackgroundColor = Color.Parse(counter.Color);
                decrementBtn.BackgroundColor = Color.Parse(counter.Color);
            };

            var deleteBtn = new Button { Text = "Usuń", BackgroundColor = Colors.Red };
            var horizontalLayout = new HorizontalStackLayout
            {
                Children = { decrementBtn, valueLabel, incrementBtn, colorBtn, resetBtn, deleteBtn },
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Center
            };

            var fullLayout = new VerticalStackLayout
            {
                Children = { nameLabel, horizontalLayout },
                VerticalOptions = LayoutOptions.Center
            };

            deleteBtn.Clicked += (s, e) =>
            {
                counters.Remove(counter);
                placeForNewCounters.Children.Remove(fullLayout);
                SaveCounters();
            };

            placeForNewCounters.Children.Add(fullLayout);
        }

        private void SaveCounters()
        {
            var root = new XElement("Counters");
            foreach (var c in counters)
            {
                root.Add(new XElement("Counter",
                    new XAttribute("Name", c.Name),
                    new XAttribute("Color", c.Color),
                    new XAttribute("StartValue", c.StartValue),
                    c.Value
                ));
            }
            root.Save(filePath);
        }

        private void LoadCounters()
        {
            if (!File.Exists(filePath))
                return;

            var document = XDocument.Load(filePath);
            var counterElements = document.Root.Elements("Counter");

            foreach (var element in counterElements)
            {
                string name = element.Attribute("Name").Value;
                int value = int.Parse(element.Value);
                string color = element.Attribute("Color").Value;
                int startValue = 0;

                var startAttribute = element.Attribute("StartValue");
                if (startAttribute != null)
                {
                    startValue = int.Parse(startAttribute.Value);
                }
                else
                {
                    startValue = value;
                }

                var counter = new Counter(name, value, color, startValue);
                counters.Add(counter);
                AddCounterToUI(counter);
            }
        }
    }
}
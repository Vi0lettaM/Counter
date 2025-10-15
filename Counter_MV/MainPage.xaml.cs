using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace Counter_MV
{
   public partial class MainPage : ContentPage
    {
        int clickCount = 0;
        List<(string name, int value, string color, int startValue)> counters = new List<(string, int, string, int)>();
        string filePath = Path.Combine(FileSystem.AppDataDirectory, "Counters.xml");

        public MainPage()
        {
            InitializeComponent();
            LoadCounters();
        }
       
        private async void AddNewCounterButton_Clicked(object sender, EventArgs e)
        {
            clickCount++;
            string counterName = "Licznik " + clickCount.ToString();

            string input = await DisplayPromptAsync(
                "Wartość początkowa licznika",
                "Wpisz wartość: ",
                keyboard: Keyboard.Numeric
            );

            if(input == null)
            {
                return;
            }

            int startValue = 0;
            int.TryParse( input, out startValue );

            string color = "Black";

            AddCounterToUI(counterName, startValue, color, startValue);
            counters.Add((counterName, startValue, color, startValue));
            SaveCounters();
        }

        private async void ChangeColor(string counterName, Button incrementBtn, Button decrementBtn)
        {
            string inputColor = await DisplayPromptAsync(
                "Kolor licznika",
                "Podaj kolor licznika (np. black, #FFF000)"
            );

            if (string.IsNullOrWhiteSpace(inputColor))
            {
                return;
            };

            try
            {
                incrementBtn.BackgroundColor = Color.Parse(inputColor);
                decrementBtn.BackgroundColor = Color.Parse(inputColor);

                for (var i = 0; i < counters.Count; i++)
                {
                    if (counters[i].name == counterName)
                    {
                        counters[i] = (counterName, counters[i].value, inputColor, counters[i].startValue);
                    }
                }                
            }
            catch
            {
                await DisplayAlert("Błąd", "Niepoprawny kolor. Wpisz proszę inny", "Ok");
            }
            SaveCounters();
        }

        private void AddCounterToUI(string counterName, int localCount, string color, int startValue)
        {
            var nameOfCounter = new Label
            {
                Text = counterName,
                HorizontalOptions = LayoutOptions.Center
            };

            var valueOfCounter = new Label
            {
                Text = localCount.ToString(),
                HorizontalOptions = LayoutOptions.Center
            };

            var incrementBtn = new Button { Text = "+" };
            incrementBtn.Clicked += (s, e) =>
            {
                localCount++;
                valueOfCounter.Text = localCount.ToString();
                UpdateCounter(counterName, localCount);
                SaveCounters();
            };
            incrementBtn.BackgroundColor = Color.Parse(color);

            var decrementBtn = new Button { Text = "-" };
            decrementBtn.Clicked += (s, e) =>
            {
                localCount--;
                valueOfCounter.Text = localCount.ToString();
                UpdateCounter(counterName, localCount);
                SaveCounters();
            };
            decrementBtn.BackgroundColor = Color.Parse(color);

            var resetBtn = new Button { Text = "Zresetuj" };
            resetBtn.Clicked += (s, e) =>
            {
                localCount = startValue;
                valueOfCounter.Text = startValue.ToString();
                UpdateCounter(counterName, localCount);
                SaveCounters();
            };         

            var colorBtn = new Button { Text = "Kolor" };
            colorBtn.Clicked += async (s, e) =>
            {
                ChangeColor(counterName, incrementBtn, decrementBtn);
            };            

            var deleteBtn = new Button { Text = "Usuń" };
            deleteBtn.BackgroundColor = Colors.Red;

            var horisontalLayout = new HorizontalStackLayout
            {
                Children = {decrementBtn, valueOfCounter, incrementBtn, colorBtn, resetBtn, deleteBtn },
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Center
            };

            var fullLayout = new VerticalStackLayout
            {
                Children = { nameOfCounter, horisontalLayout },
                VerticalOptions = LayoutOptions.Center
            };
            
            deleteBtn.Clicked += (s, e) =>
            {
                RemoveCounter(counterName);
                placeForNewCounters.Children.Remove(fullLayout);
                SaveCounters();
            };

            placeForNewCounters.Children.Add(fullLayout);
        }

        private void UpdateCounter(string name, int newValue)
        {
            for (var i = 0; i < counters.Count; i++)
            {
                if (counters[i].name == name)
                {
                    counters[i] = (name, newValue, counters[i].color, counters[i].startValue);
                }
            }
        }

        private void RemoveCounter(string name)
        {
            for(var i = 0; i < counters.Count; i++)
            {
                if(counters[i].name == name)
                {
                    counters.RemoveAt(i);
                    break;
                }
            }
        }

        private void SaveCounters()
        {
            var root = new XElement("Counters");
            foreach (var c in counters)
            {
                root.Add(new XElement("Counter",
                    new XAttribute("Name", c.name),
                    new XAttribute("Value", c.value),
                    new XAttribute("Color", c.color),
                    new XAttribute("StartValue", c.startValue)
                ));
            }

            root.Save(filePath);
        }

        private void LoadCounters()
        {
            if(File.Exists(filePath))
            {
                var document = XDocument.Load(filePath);
                var counterElements = document.Root.Elements("Counter");

                foreach (var element in counterElements)
                {
                    string name = element.Attribute("Name").Value;
                    int value = int.Parse(element.Attribute("Value").Value);
                    string color = element.Attribute("Color").Value;
                    int startValue = 0;

                    var startAttribute = element.Attribute("StartValue");
                    if(startAttribute != null)
                    {
                        startValue = int.Parse(startAttribute.Value);
                    }
                    else
                    {
                        startValue = value;
                    }

                    counters.Add((name, value, color, startValue));
                    AddCounterToUI(name, value, color, startValue);
                    clickCount++;
                }
            }
        }
    }
}
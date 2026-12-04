using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace BrawlBoxes
{
    public enum Rarity
    {
        Rare,       // Редкий
        SuperRare,  // Сверхредкий
        Epic,       // Эпический
        Mythic,     // Мифический
        Legendary,  // Легендарный
        GemsReward  // Награда гемами в рулетке
    }

    public class Brawler : INotifyPropertyChanged
    {
        private bool _isUnlocked;

        public string Name { get; set; }
        public string Icon { get; set; }
        public Rarity Rarity { get; set; }

        public bool IsUnlocked
        {
            get => _isUnlocked;
            set
            {
                _isUnlocked = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CardOpacity));
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        public double CardOpacity => IsUnlocked ? 1.0 : 0.32;
        public string StatusText => IsUnlocked ? "✓ ПОЛУЧЕН" : "Не открыт";
        public Brush StatusColor => IsUnlocked ? Brushes.LightGreen : Brushes.Gray;

        public string RarityTitle => Rarity switch
        {
            Rarity.Rare => "РЕДКИЙ",
            Rarity.SuperRare => "СВЕРХРЕДКИЙ",
            Rarity.Epic => "ЭПИЧЕСКИЙ",
            Rarity.Mythic => "МИФИЧЕСКИЙ",
            Rarity.Legendary => "ЛЕГЕНДАРНЫЙ",
            Rarity.GemsReward => "ГЕМЫ",
            _ => ""
        };

        public Brush RarityColor => Rarity switch
        {
            Rarity.Rare => new SolidColorBrush(Color.FromRgb(46, 204, 113)),
            Rarity.SuperRare => new SolidColorBrush(Color.FromRgb(52, 152, 219)),
            Rarity.Epic => new SolidColorBrush(Color.FromRgb(155, 89, 182)),
            Rarity.Mythic => new SolidColorBrush(Color.FromRgb(231, 76, 60)),
            Rarity.Legendary => new SolidColorBrush(Color.FromRgb(241, 196, 15)),
            Rarity.GemsReward => new SolidColorBrush(Color.FromRgb(0, 230, 118)),
            _ => Brushes.White
        };

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class DropReward
    {
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Icon { get; set; }
        public Rarity Rarity { get; set; }
        public Brush Color { get; set; }
        public Brawler BrawlerRef { get; set; }
        public int GemsAmount { get; set; }
    }

    public partial class MainWindow : Window
    {
        private int _gems = 300;
        private int _coins = 500;
        private int _boxesOpened = 0;
        private bool _isSpinning = false;
        private bool _victoryShown = false;
        private readonly Random _random = new Random();

        private const double CardWidth = 150;
        private const double CardGap = 16;
        private const double TotalCardStep = CardWidth + CardGap;

        public ObservableCollection<Brawler> Brawlers { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            InitBrawlers();
            UpdateCurrencyUI();
            PopulateInitialRoulette();
        }

        private void InitBrawlers()
        {
            Brawlers = new ObservableCollection<Brawler>
            {
                // Редкие (8)
                new Brawler { Name = "Шелли", Icon = "🤠", Rarity = Rarity.Rare },
                new Brawler { Name = "Нита", Icon = "🐻", Rarity = Rarity.Rare },
                new Brawler { Name = "Кольт", Icon = "🔫", Rarity = Rarity.Rare },
                new Brawler { Name = "Булл", Icon = "🐂", Rarity = Rarity.Rare },
                new Brawler { Name = "Брок", Icon = "🚀", Rarity = Rarity.Rare },
                new Brawler { Name = "Эль Примо", Icon = "🤼", Rarity = Rarity.Rare },
                new Brawler { Name = "Барли", Icon = "🍾", Rarity = Rarity.Rare },
                new Brawler { Name = "Роза", Icon = "🥊", Rarity = Rarity.Rare },

                // Сверхредкие (7)
                new Brawler { Name = "Поко", Icon = "🎸", Rarity = Rarity.SuperRare },
                new Brawler { Name = "Рико", Icon = "🤖", Rarity = Rarity.SuperRare },
                new Brawler { Name = "Дэррил", Icon = "🛢️", Rarity = Rarity.SuperRare },
                new Brawler { Name = "Пенни", Icon = "🏴‍☠️", Rarity = Rarity.SuperRare },
                new Brawler { Name = "Карл", Icon = "⛏️", Rarity = Rarity.SuperRare },
                new Brawler { Name = "Джеки", Icon = "🚧", Rarity = Rarity.SuperRare },
                new Brawler { Name = "Гас", Icon = "🎈", Rarity = Rarity.SuperRare },

                // Эпические (7)
                new Brawler { Name = "Пайпер", Icon = "☂️", Rarity = Rarity.Epic },
                new Brawler { Name = "Пэм", Icon = "🔧", Rarity = Rarity.Epic },
                new Brawler { Name = "Фрэнк", Icon = "🔨", Rarity = Rarity.Epic },
                new Brawler { Name = "Биби", Icon = "⚾", Rarity = Rarity.Epic },
                new Brawler { Name = "Беа", Icon = "🐝", Rarity = Rarity.Epic },
                new Brawler { Name = "Эдгар", Icon = "🧣", Rarity = Rarity.Epic },
                new Brawler { Name = "Грифф", Icon = "🏧", Rarity = Rarity.Epic },

                // Мифические (5)
                new Brawler { Name = "Мортис", Icon = "🦇", Rarity = Rarity.Mythic },
                new Brawler { Name = "Тара", Icon = "🃏", Rarity = Rarity.Mythic },
                new Brawler { Name = "Джин", Icon = "🧞", Rarity = Rarity.Mythic },
                new Brawler { Name = "Макс", Icon = "⚡", Rarity = Rarity.Mythic },
                new Brawler { Name = "Байрон", Icon = "🐍", Rarity = Rarity.Mythic },

                // Легендарные (5)
                new Brawler { Name = "Спайк", Icon = "🌵", Rarity = Rarity.Legendary },
                new Brawler { Name = "Ворон", Icon = "🦅", Rarity = Rarity.Legendary },
                new Brawler { Name = "Леон", Icon = "🦎", Rarity = Rarity.Legendary },
                new Brawler { Name = "Сэнди", Icon = "💤", Rarity = Rarity.Legendary },
                new Brawler { Name = "Амбер", Icon = "🔥", Rarity = Rarity.Legendary }
            };

            BrawlersGrid.ItemsSource = Brawlers;
            UpdateProgressUI();
        }

        private void UpdateCurrencyUI()
        {
            GemsText.Text = _gems.ToString();
            CoinsText.Text = _coins.ToString();
        }

        private void UpdateProgressUI()
        {
            int unlocked = Brawlers.Count(b => b.IsUnlocked);
            int total = Brawlers.Count;
            CollectionTab.Header = $"МОИ БОЙЦЫ ({unlocked}/{total})";
            ProgressText.Text = $"{unlocked} / {total}";
        }

        private void PopulateInitialRoulette()
        {
            RouletteCanvas.Children.Clear();
            RouletteTransform.BeginAnimation(TranslateTransform.XProperty, null);
            RouletteTransform.X = 0;

            for (int i = 0; i < 12; i++)
            {
                var sample = CreateRandomFillerReward();
                var card = BuildRouletteCard(sample);
                Canvas.SetLeft(card, i * TotalCardStep + 10);
                Canvas.SetTop(card, 5);
                RouletteCanvas.Children.Add(card);
            }
        }

        private UIElement BuildRouletteCard(DropReward reward)
        {
            var border = new Border
            {
                Width = CardWidth,
                Height = 185,
                CornerRadius = new CornerRadius(14),
                Background = new SolidColorBrush(Color.FromRgb(30, 36, 66)),
                BorderBrush = reward.Color,
                BorderThickness = new Thickness(3),
                Padding = new Thickness(8)
            };

            var stack = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            stack.Children.Add(new TextBlock
            {
                Text = reward.SubTitle,
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = reward.Color,
                HorizontalAlignment = HorizontalAlignment.Center
            });

            var avatarCircle = new Border
            {
                Width = 72,
                Height = 72,
                CornerRadius = new CornerRadius(36),
                Background = new SolidColorBrush(Color.FromRgb(19, 22, 41)),
                Margin = new Thickness(0, 10, 0, 10),
                Child = new TextBlock
                {
                    Text = reward.Icon,
                    FontSize = 36,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            stack.Children.Add(avatarCircle);

            stack.Children.Add(new TextBlock
            {
                Text = reward.Title,
                FontSize = 14,
                FontWeight = FontWeights.Black,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            });

            border.Child = stack;
            return border;
        }

        private DropReward CreateGemsReward(int amount)
        {
            return new DropReward
            {
                Title = $"+{amount} ГЕМОВ",
                SubTitle = "БОНУС ГЕМАМИ",
                Icon = "💎",
                Rarity = Rarity.GemsReward,
                Color = new SolidColorBrush(Color.FromRgb(0, 230, 118)),
                GemsAmount = amount
            };
        }

        private DropReward CreateBrawlerReward(Brawler b)
        {
            return new DropReward
            {
                Title = b.Name.ToUpper(),
                SubTitle = b.RarityTitle,
                Icon = b.Icon,
                Rarity = b.Rarity,
                Color = b.RarityColor,
                BrawlerRef = b
            };
        }

        private DropReward CreateRandomFillerReward()
        {
            if (_random.Next(100) < 28)
            {
                int[] gemPacks = { 15, 25, 40, 60, 100 };
                return CreateGemsReward(gemPacks[_random.Next(gemPacks.Length)]);
            }

            var locked = Brawlers.Where(b => !b.IsUnlocked).ToList();
            var pool = locked.Count > 0 ? locked : Brawlers.ToList();
            return CreateBrawlerReward(pool[_random.Next(pool.Count)]);
        }

        private void AddGems_Click(object sender, RoutedEventArgs e)
        {
            _gems += 100;
            UpdateCurrencyUI();
            MainSnackbar.MessageQueue?.Enqueue("💎 Начислено +100 гемов!");
        }

        private async void OpenBrawlBox_Click(object sender, RoutedEventArgs e) =>
            await SpinRouletteAsync(cost: 10, gemsChance: 35, minGems: 15, maxGems: 30,
                rareW: 55, superRareW: 28, epicW: 12, mythicW: 4, legW: 1);

        private async void OpenBigBox_Click(object sender, RoutedEventArgs e) =>
            await SpinRouletteAsync(cost: 30, gemsChance: 30, minGems: 35, maxGems: 65,
                rareW: 32, superRareW: 32, epicW: 22, mythicW: 10, legW: 4);

        private async void OpenMegaBox_Click(object sender, RoutedEventArgs e) =>
            await SpinRouletteAsync(cost: 80, gemsChance: 25, minGems: 90, maxGems: 150,
                rareW: 12, superRareW: 23, epicW: 30, mythicW: 22, legW: 13);

        private async Task SpinRouletteAsync(int cost, int gemsChance, int minGems, int maxGems,
            int rareW, int superRareW, int epicW, int mythicW, int legW)
        {
            if (_isSpinning) return;

            var lockedBrawlers = Brawlers.Where(b => !b.IsUnlocked).ToList();
            if (lockedBrawlers.Count == 0)
            {
                ShowVictoryScreen();
                return;
            }

            if (_gems < cost)
            {
                MainSnackbar.MessageQueue?.Enqueue("❌ Недостаточно гемов! Нажмите '+' сверху.");
                return;
            }

            _isSpinning = true;
            SetButtonsEnabled(false);

            _gems -= cost;
            _boxesOpened++;
            UpdateCurrencyUI();

            // 1. Выбираем финальный приз (Гемы или Новый Боец без повторок)
            DropReward wonReward;
            if (_random.Next(1, 101) <= gemsChance)
            {
                int wonGems = _random.Next(minGems, maxGems + 1);
                wonReward = CreateGemsReward(wonGems);
            }
            else
            {
                wonReward = RollUniqueBrawler(lockedBrawlers, rareW, superRareW, epicW, mythicW, legW);
            }

            // 2. Размещаем 42 карточки на Canvas с точными координатами X
            const int totalCards = 42;
            const int winningIndex = 35;

            RouletteCanvas.Children.Clear();
            RouletteTransform.BeginAnimation(TranslateTransform.XProperty, null);
            RouletteTransform.X = 0;

            for (int i = 0; i < totalCards; i++)
            {
                var item = (i == winningIndex) ? wonReward : CreateRandomFillerReward();
                var card = BuildRouletteCard(item);
                Canvas.SetLeft(card, i * TotalCardStep + 10);
                Canvas.SetTop(card, 5);
                RouletteCanvas.Children.Add(card);
            }

            // 3. Плавная анимация прокрута до центрального красного указателя
            double containerWidth = RouletteViewport.ActualWidth;
            if (containerWidth <= 0) containerWidth = 1000;

            double randomOffsetInsideCard = _random.Next(-35, 36);
            double cardCenter = (winningIndex * TotalCardStep) + 10 + (CardWidth / 2.0);
            double targetX = (containerWidth / 2.0) - cardCenter + randomOffsetInsideCard;

            var spinAnim = new DoubleAnimation
            {
                From = 0,
                To = targetX,
                Duration = TimeSpan.FromSeconds(3.4),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var tcs = new TaskCompletionSource<bool>();
            spinAnim.Completed += (s, args) => tcs.SetResult(true);
            RouletteTransform.BeginAnimation(TranslateTransform.XProperty, spinAnim);

            await tcs.Task;

            // 4. Выдача награды
            ApplyReward(wonReward);

            SetButtonsEnabled(true);
            _isSpinning = false;

            // 5. Проверка: выбиты ли все бойцы
            if (Brawlers.All(b => b.IsUnlocked) && !_victoryShown)
            {
                await Task.Delay(750);
                ShowVictoryScreen();
            }
        }

        private DropReward RollUniqueBrawler(List<Brawler> lockedBrawlers,
            int rareW, int superRareW, int epicW, int mythicW, int legW)
        {
            var availableRarities = new List<(Rarity rarity, int weight)>
            {
                (Rarity.Rare, rareW),
                (Rarity.SuperRare, superRareW),
                (Rarity.Epic, epicW),
                (Rarity.Mythic, mythicW),
                (Rarity.Legendary, legW)
            }
            .Where(x => lockedBrawlers.Any(b => b.Rarity == x.rarity))
            .ToList();

            int totalWeight = availableRarities.Sum(x => x.weight);
            int roll = _random.Next(1, totalWeight + 1);

            Rarity chosenRarity = availableRarities.Last().rarity;
            int cumulative = 0;
            foreach (var item in availableRarities)
            {
                cumulative += item.weight;
                if (roll <= cumulative)
                {
                    chosenRarity = item.rarity;
                    break;
                }
            }

            var pool = lockedBrawlers.Where(b => b.Rarity == chosenRarity).ToList();
            var chosenBrawler = pool[_random.Next(pool.Count)];
            return CreateBrawlerReward(chosenBrawler);
        }

        private void ApplyReward(DropReward reward)
        {
            ResultIconText.Text = reward.Icon;
            ResultBorder.BorderBrush = reward.Color;

            if (reward.Rarity == Rarity.GemsReward)
            {
                _gems += reward.GemsAmount;
                UpdateCurrencyUI();
                ResultTitleText.Text = $"ВЫПАЛО +{reward.GemsAmount} ГЕМОВ!";
                ResultTitleText.Foreground = reward.Color;
                ResultSubText.Text = "Гемы зачислены на ваш баланс!";
            }
            else if (reward.BrawlerRef != null)
            {
                reward.BrawlerRef.IsUnlocked = true;
                int bonusCoins = ((int)reward.BrawlerRef.Rarity + 1) * 100;
                _coins += bonusCoins;

                UpdateCurrencyUI();
                UpdateProgressUI();

                ResultTitleText.Text = $"НОВЫЙ БОЕЦ: {reward.BrawlerRef.Name.ToUpper()}!";
                ResultTitleText.Foreground = reward.Color;
                ResultSubText.Text = $"{reward.BrawlerRef.RarityTitle} • Бонус +{bonusCoins} монет";
            }
        }

        private void ShowVictoryScreen()
        {
            _victoryShown = true;
            VictoryStatsText.Text = $"Вы собрали всех {Brawlers.Count} уникальных бойцов!\nОткрыто ящиков за игру: {_boxesOpened}";
            VictoryOverlay.Visibility = Visibility.Visible;
        }

        private void CloseVictory_Click(object sender, RoutedEventArgs e)
        {
            VictoryOverlay.Visibility = Visibility.Collapsed;
        }

        private void RestartGame_Click(object sender, RoutedEventArgs e)
        {
            foreach (var b in Brawlers)
                b.IsUnlocked = false;

            _gems = 300;
            _coins = 500;
            _boxesOpened = 0;
            _victoryShown = false;

            UpdateCurrencyUI();
            UpdateProgressUI();
            PopulateInitialRoulette();

            ResultIconText.Text = "🎰";
            ResultTitleText.Text = "НОВАЯ ИГРА НАЧАТА!";
            ResultTitleText.Foreground = Brushes.White;
            ResultSubText.Text = "Все 32 бойца снова ждут в ящиках!";
            ResultBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(57, 66, 112));

            VictoryOverlay.Visibility = Visibility.Collapsed;
        }

        private void SetButtonsEnabled(bool isEnabled)
        {
            BtnBrawlBox.IsEnabled = isEnabled;
            BtnBigBox.IsEnabled = isEnabled;
            BtnMegaBox.IsEnabled = isEnabled;
        }
    }
}

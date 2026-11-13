using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using SushiGo.Domain;
using SushiGov3.Properties;

namespace SushiGov3.Views
{
    public partial class PlaytestView : UserControl
    {
        private const int HandSize = 8;
        private const double CardWidth = 200;
        private const double CardHeight = 296;
        private const double CardSpacing = 10;
        private const string ToolTipStyleKey = "CardToolTipStyle";
        private const string ToolTipNameStyleKey = "CardToolTipNameStyle";
        private const string ToolTipDividerStyleKey = "CardToolTipDividerStyle";
        private const string ToolTipDescriptionStyleKey = "CardToolTipDescriptionStyle";

        private readonly Deck deck = new Deck(CardCatalog.Cards, new Random());
        private List<CardDefinition> hand = new List<CardDefinition>();

        public PlaytestView()
        {
            InitializeComponent();
            deck.Shuffle();
            DrawHand();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ViewNavigator.NavigateTo(new LogInMenuView());
        }

        private void ReloadButton_Click(object sender, RoutedEventArgs e)
        {
            deck.Return(hand);
            deck.Shuffle();
            DrawHand();
        }

        private void DrawHand()
        {
            hand = deck.Draw(HandSize);
            HandPanel.Children.Clear();

            foreach (CardDefinition card in hand)
            {
                HandPanel.Children.Add(CreateCardImage(card));
            }

            DeckCountText.Text = string.Format(Strings.DeckCountText, deck.Count);
        }

        private Image CreateCardImage(CardDefinition card)
        {
            return new Image
            {
                Source = CardResources.GetArtwork(card.Root),
                Width = CardWidth,
                Height = CardHeight,
                Margin = new Thickness(CardSpacing),
                ToolTip = CreateCardToolTip(card)
            };
        }

        private ToolTip CreateCardToolTip(CardDefinition card)
        {
            StackPanel toolTipContent = new StackPanel();

            toolTipContent.Children.Add(new TextBlock
            {
                Text = CardResources.GetName(card.Root),
                Style = FindStyle(ToolTipNameStyleKey)
            });

            toolTipContent.Children.Add(new Border
            {
                Style = FindStyle(ToolTipDividerStyleKey)
            });

            toolTipContent.Children.Add(new TextBlock
            {
                Text = CardResources.GetDescription(card.Root),
                Style = FindStyle(ToolTipDescriptionStyleKey)
            });

            return new ToolTip
            {
                Content = toolTipContent,
                Style = FindStyle(ToolTipStyleKey)
            };
        }

        private Style FindStyle(string styleKey)
        {
            return (Style)FindResource(styleKey);
        }
    }
}

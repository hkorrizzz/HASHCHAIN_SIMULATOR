using System.Security.Cryptography;
using System.Text;

namespace hashchain_project
{
    public partial class MainPage : ContentPage
    {
        private List<Block> blockchain = new List<Block>();
        private List<Transaction> pendingTransactions = new List<Transaction>();
        private const int MAX_TRANSACTIONS = 5;
        private int blockCounter = 0;
        private int selectedBlockNumber = -1;

        public MainPage()
        {
            InitializeComponent();
            UpdateUI();
            Task.Run(() => TestCycle());
        }

        string hashBack;
        private int tamperedBlockIndex = -1;
        private async Task TestCycle()
        {
            while (true)
            {
                List<Block> nowBlockchain = blockchain;
                
                for (int i = 1; i < blockchain.Count; i++)
                {
                    Block currentBlock = blockchain[i];
                    Block previousBlock = blockchain[i - 1];

                    if (currentBlock.PreviousHash != previousBlock.Hash)
                    {
                        tamperedBlockIndex = i - 1;
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            await DisplayAlert("ПОПЫТКА ВЗЛОМА!",
                    $"Обнаружена попытка взлома блока #{previousBlock.BlockNumber}!\n\n" +
                    $"Оригинальный хеш: {hashBack}\n" +
                    $"Хеш изменённых данных: {currentBlock.PreviousHash}\n\n" +
                    
                    $"Хеши не совпадают! Взлом предотвращен.\n\n", 
                    "OK");
                        
                        });

                        if (tamperedBlockIndex >= 0 && tamperedBlockIndex < blockchain.Count)
                        {
                            blockchain[tamperedBlockIndex].Hash = hashBack;
                        }
                    }
                    await Task.Delay(500);
                }
            }
        }


        private async void OnAddTransactionClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdNumberEntry.Text))
            {
                await DisplayAlert("Ошибка", $"Заполните поле идентификационный номер!", "OK");
                return;
            }
            try
            {
                Transaction newTransaction = new Transaction
                {
                    IdNumber = IdNumberEntry.Text,
                    Type = TransactionTypePicker.SelectedItem?.ToString(),
                    TimeStamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")
                };

                pendingTransactions.Add(newTransaction);

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TransactionCountLabel.Text = $"Транзакций в блоке: {pendingTransactions.Count}/{MAX_TRANSACTIONS}";
                });

                if (pendingTransactions.Count >= MAX_TRANSACTIONS)
                {
                    await Task.Delay(100);
                    CreateNewBlock();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Ошибка при добавлении транзакции!", "OK");
            }
        }
        private async void CreateNewBlock()
        {
            try
            {
                blockCounter++;
                Block previousBlock = blockchain.LastOrDefault();
                string previousHash = previousBlock?.Hash ?? "0000000000000000000000000000000000000000000000000000000000000000";

                Block newBlock = new Block
                {
                    BlockNumber = blockCounter,
                    Transactions = new List<Transaction>(pendingTransactions),
                    TimeStamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"),
                    PreviousHash = previousHash
                };
                newBlock.Hash = CalculateHash(newBlock.GetTransactionsString(), newBlock.PreviousHash, newBlock.TimeStamp);

                blockchain.Add(newBlock);
                pendingTransactions.Clear();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TransactionCountLabel.Text = $"Транзакций в блоке: 0/{MAX_TRANSACTIONS}";
                    UpdateUI();
                });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Ошибка при создании блока!", "OK");
            }
        }
        private string CalculateHash(string data, string previousHash, string timeStamp)
        {
            SHA256 sha256 = SHA256.Create();
            string rawData = data + previousHash + timeStamp;
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            return Convert.ToBase64String(bytes);
        }


        private void UpdateUI()
        {
            try
            {
                BlocksContainer.Children.Clear();

                if (blockchain.Count == 0)
                {
                    Label emptyLabel = new Label
                    {
                        Text = "Блоков пока нет. Проведите 5 транзакций для создания первого блока.",
                        TextColor = Color.FromArgb("#888888"),
                        HorizontalOptions = LayoutOptions.Center,
                        Margin = new Thickness(0, 20, 0, 0)
                    };
                    BlocksContainer.Children.Add(emptyLabel);
                    return;
                } 

                for (int i = 0; i < blockchain.Count; i++)
                {
                    Block block = blockchain[i];
                    if (block == null) continue;

                    Frame blockFrame = new Frame
                    {
                        BorderColor = Color.FromArgb("#2196F3"),
                        BackgroundColor = Color.FromArgb("#1A2332"),
                        Padding = 5,
                        Margin = new Thickness(0, 0, 0, 5),
                        CornerRadius = 8
                    };

                    VerticalStackLayout stackLayout = new VerticalStackLayout();
                    Button blockButton = new Button
                    {
                        Text = $"Блок #{block.BlockNumber})",
                        BackgroundColor = Color.FromArgb("#2196F3"),
                        TextColor = Colors.White,
                        ClassId = block.BlockNumber.ToString(),
                        CornerRadius = 5
                    };
                    string hashDisplay = block.Hash;
                    Label hashLabel = new Label
                    {
                        Text = $"Хеш: {hashDisplay}",
                        FontSize = 10,
                        TextColor = Color.FromArgb("#AAAAAA"),
                        Margin = new Thickness(5, 0, 0, 0)
                    };
                    stackLayout.Children.Add(blockButton);
                    stackLayout.Children.Add(hashLabel);


                    VerticalStackLayout detailsPanel = new VerticalStackLayout
                    {
                        IsVisible = false,
                        Padding = new Thickness(20, 5),
                        ClassId = $"details_{block.BlockNumber}"
                    };
                    string prevHashDisplay = block.PreviousHash;
                    Label prevHashLabel = new Label
                    {
                        Text = $"Предыдущий хеш: {prevHashDisplay}",
                        FontSize = 10,
                        TextColor = Color.FromArgb("#AAAAAA")
                    };
                    detailsPanel.Children.Add(prevHashLabel);
                    Label timeLabel = new Label
                    {
                        Text = $"Время создания: {block.TimeStamp}",
                        FontSize = 10,
                        TextColor = Color.FromArgb("#AAAAAA")
                    };
                    detailsPanel.Children.Add(timeLabel);
                    Label txHeaderLabel = new Label
                    {
                        Text = "Транзакции:",
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#FFFFFF"),
                        Margin = new Thickness(0, 5, 0, 0)
                    };
                    detailsPanel.Children.Add(txHeaderLabel);
                    if (block.Transactions != null)
                    {
                            Label txLabel = new Label
                            {
                                Text = block.GetTransactionsString(),
                                FontSize = 12,
                                TextColor = Color.FromArgb("#CCCCCC"),
                                Margin = new Thickness(10, 0, 0, 2)
                            };
                            detailsPanel.Children.Add(txLabel);
                        
                    }

                    blockButton.Clicked += (s, e) =>
                    {
                        detailsPanel.IsVisible = !detailsPanel.IsVisible;
                    };

                    stackLayout.Children.Add(detailsPanel);
                    blockFrame.Content = stackLayout;
                    BlocksContainer.Children.Add(blockFrame);
                }
            }
            catch (Exception ex)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlert("Ошибка UI", $"Ошибка обновления интерфейса!", "OK");
                });
            }
        }

        private void OnFindBlockClicked(object sender, EventArgs e)
        {
                if (string.IsNullOrWhiteSpace(BlockNumberEntry.Text) || !int.TryParse(BlockNumberEntry.Text, out int blockNumber))
                {
                    DisplayAlert("Ошибка", "Введите корректный номер блока!", "OK");
                    return;
                }

                Block foundBlock = blockchain.FirstOrDefault(b => b.BlockNumber == blockNumber);
                if (foundBlock == null)
                {
                    SelectedBlockHashLabel.Text = $"Блок #{blockNumber} не найден";
                    SelectedBlockHashLabel.TextColor = Colors.Red;
                    selectedBlockNumber = -1;
                }
                else
                {
                    selectedBlockNumber = blockNumber;
                    string hashDisplay = foundBlock.Hash;
                    SelectedBlockHashLabel.Text = $"Хеш блока #{blockNumber}: {hashDisplay}";
                    SelectedBlockHashLabel.TextColor = Color.FromArgb("#4CAF50");
                    Fill(foundBlock);
                } 
        }

        private async void OnTamperBlockClicked(object sender, EventArgs e)
        {
            try
            {
                if (selectedBlockNumber == -1)
                {
                    await DisplayAlert("Ошибка", "Сначала найдите блок по номеру", "OK");
                    return;
                }
                    
                Block selectedBlock = blockchain.FirstOrDefault(b => b.BlockNumber == selectedBlockNumber);

                if (selectedBlock == null)
                {
                    await DisplayAlert("Ошибка", "Выбранный блок не найден", "OK");
                    return;
                }
                Block tempBlock = new Block
                {
                    BlockNumber = selectedBlock.BlockNumber,
                    TimeStamp = selectedBlock.TimeStamp,
                    PreviousHash = selectedBlock.PreviousHash,
                    Transactions = new List<Transaction>()
                };
                tempBlock.Transactions.Add(new Transaction
                {
                    IdNumber = TamperId1.Text,
                    Type = TamperType1.SelectedItem?.ToString(),
                    TimeStamp = TamperDate1.Date.ToString("dd.MM.yyyy") + " " + TamperTime1.Text
                });
                tempBlock.Transactions.Add(new Transaction
                {
                    IdNumber = TamperId2.Text,
                    Type = TamperType2.SelectedItem?.ToString(),
                    TimeStamp = TamperDate2.Date.ToString("dd.MM.yyyy") + " " + TamperTime2.Text
                });
                tempBlock.Transactions.Add(new Transaction
                {
                    IdNumber = TamperId3.Text,
                    Type = TamperType3.SelectedItem?.ToString(),
                    TimeStamp = TamperDate3.Date.ToString("dd.MM.yyyy") + " " + TamperTime3.Text
                });
                tempBlock.Transactions.Add(new Transaction
                {
                    IdNumber = TamperId4.Text,
                    Type = TamperType4.SelectedItem?.ToString(),
                    TimeStamp = TamperDate4.Date.ToString("dd.MM.yyyy") + " " + TamperTime4.Text
                });
                tempBlock.Transactions.Add(new Transaction
                {
                    IdNumber = TamperId5.Text,
                    Type = TamperType5.SelectedItem?.ToString(),
                    TimeStamp = TamperDate5.Date.ToString("dd.MM.yyyy") + " " + TamperTime5.Text
                });
                string newHash = CalculateHash(tempBlock.GetTransactionsString(), tempBlock.PreviousHash, tempBlock.TimeStamp);

                string hashDisplay = selectedBlock.Hash;
                hashBack = hashDisplay;
                selectedBlock.Hash = newHash;
         

                BlockNumberEntry.Text = string.Empty;
                selectedBlockNumber = -1;
                SelectedBlockHashLabel.Text = "Хеш блока: не выбран";
                SelectedBlockHashLabel.TextColor = Color.FromArgb("#888888");
                TamperStatusLabel.Text = "";
                TamperId1.Text = ""; TamperTime1.Text = "";
                TamperType1.SelectedIndex = 0;
                TamperId2.Text = ""; TamperTime2.Text = "";
                TamperType2.SelectedIndex = 0;
                TamperId3.Text = ""; TamperTime3.Text = "";
                TamperType3.SelectedIndex = 0;
                TamperId4.Text = ""; TamperTime4.Text = "";
                TamperType4.SelectedIndex = 0;
                TamperId5.Text = ""; TamperTime5.Text = "";
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Ошибка при попытке взлома!", "OK");
            }
        }



        private void Fill(Block block)
        {
            try { 
            TamperId1.Text = block.Transactions.ToArray()[0].IdNumber; TamperTime1.Text = block.Transactions.ToArray()[0].TimeStamp.Split(" ")[1];
            TamperType1.SelectedIndex = GetTypeIndex(block.Transactions.ToArray()[0].Type);
            TamperId2.Text = block.Transactions.ToArray()[1].IdNumber; TamperTime2.Text = block.Transactions.ToArray()[1].TimeStamp.Split(" ")[1];
            TamperType2.SelectedIndex = GetTypeIndex(block.Transactions.ToArray()[1].Type);
            TamperId3.Text = block.Transactions.ToArray()[2].IdNumber; TamperTime3.Text = block.Transactions.ToArray()[2].TimeStamp.Split(" ")[1];
            TamperType3.SelectedIndex = GetTypeIndex(block.Transactions.ToArray()[2].Type);
            TamperId4.Text = block.Transactions.ToArray()[3].IdNumber; TamperTime4.Text = block.Transactions.ToArray()[3].TimeStamp.Split(" ")[1];
            TamperType4.SelectedIndex = GetTypeIndex(block.Transactions.ToArray()[3].Type);
            TamperId5.Text = block.Transactions.ToArray()[4].IdNumber; TamperTime5.Text = block.Transactions.ToArray()[4].TimeStamp.Split(" ")[1];
            TamperType5.SelectedIndex = GetTypeIndex(block.Transactions.ToArray()[4].Type);
            }
            catch (Exception ex) { }


        }
        private int GetTypeIndex(string type)
        {
            switch (type)
            {
                case "Рождение теленка":
                case "Рождение":
                    return 0;
                case "Прививка теленку":
                case "Прививка":
                    return 1;
                case "Убой теленка":
                case "Убой":
                    return 2;
                default:
                    return 0;
            }
        }
    }
}
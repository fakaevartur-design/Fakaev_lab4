using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading;
using System.Windows;
using System.Threading.Tasks;

namespace VisualProgFakaev_lab4
{
    public partial class MainViewModel : ObservableObject
    {
        // Наблюдаемые свойства 
        private readonly ArraySorter _sorter;
        private int[] _originalArray;

        [ObservableProperty]
        private int _arraySize = 1000;

        [ObservableProperty]
        private string _originalArrayString;

        [ObservableProperty]
        private string _bubbleSortResult;

        [ObservableProperty]
        private string _quickSortResult;

        [ObservableProperty]
        private string _insertionSortResult;

        [ObservableProperty]
        private string _totalComparisons = "Общее число сравнений: 0";

        // Асинхронные команды (умеют отслеживать состояние выполнения IsRunning)
        public IAsyncRelayCommand GenerateArrayCommand { get; }
        public IAsyncRelayCommand BubbleSortCommand { get; }
        public IAsyncRelayCommand QuickSortCommand { get; }
        public IAsyncRelayCommand InsertionSortCommand { get; }
        public MainViewModel()
        {
            _sorter = new ArraySorter();
            GenerateArrayCommand = new AsyncRelayCommand(GenerateArrayAsync, CanGenerateArray);
            BubbleSortCommand = new AsyncRelayCommand(BubbleSortAsync, CanSortBubble);
            QuickSortCommand = new AsyncRelayCommand(QuickSortAsync, CanSortQuick);
            InsertionSortCommand = new AsyncRelayCommand(InsertionSortAsync, CanSortInsertion);
        }
        private bool CanGenerateArray() => !GenerateArrayCommand.IsRunning;
        private bool CanSortBubble() => _originalArray != null && !BubbleSortCommand.IsRunning;
        private bool CanSortQuick() => _originalArray != null && !QuickSortCommand.IsRunning;
        private bool CanSortInsertion() => _originalArray != null && !InsertionSortCommand.IsRunning;
        private async Task GenerateArrayAsync()
        {
            // Имитация небольшой задержки (как в методичке)
            await Task.Delay(100);

            _originalArray = _sorter.GenerateRandomArray(ArraySize);
            OriginalArrayString = "Исходный массив: " + string.Join(", ", _originalArray, 0, Math.Min(20, _originalArray.Length)) + (ArraySize > 20 ? "..." : "");

            BubbleSortResult = QuickSortResult = InsertionSortResult = null;
            TotalComparisons = "Общее число сравнений: 0";
            // После генерации массива вручную уведомляем кнопки сортировок, что теперь они могут работать
            BubbleSortCommand.NotifyCanExecuteChanged();
            QuickSortCommand.NotifyCanExecuteChanged();
            InsertionSortCommand.NotifyCanExecuteChanged();
        }
        // Пузырьковая сортировка
        private async Task BubbleSortAsync()
        {
            // 1. Выполняется в UI-потоке (кнопка в этот момент уже заблокирована командой)
            BubbleSortResult = "Сортируется...";

            // 2. Отдаём задачу в пул потоков и освобождаем UI-поток до получения результата
            var result = await _sorter.BubbleSortAsync(_originalArray);

            // 3. После await мы автоматически снова в UI-потоке! Никакой _uiContext.Post не нужен
            BubbleSortResult = $"Пузырьковая: {FormatArray(result.SortedArray)}, время: {result.ElapsedMilliseconds:F2} мс, сравнений: {result.Comparisons}";
            UpdateTotalComparisons();
        }

        // Быстрая сортировка 
        private async Task QuickSortAsync()
        {
            QuickSortResult = "Сортируется...";
            var result = await _sorter.QuickSortAsync(_originalArray);
            QuickSortResult = $"Быстрая: {FormatArray(result.SortedArray)}, время: {result.ElapsedMilliseconds:F2} мс, сравнений: {result.Comparisons}";
            UpdateTotalComparisons();
        }


        // Сортировка вставками 
        private async Task InsertionSortAsync()
        {
            InsertionSortResult = "Сортируется...";
            var result = await _sorter.InsertionSortAsync(_originalArray);
            InsertionSortResult = $"Вставками: {FormatArray(result.SortedArray)}, время: {result.ElapsedMilliseconds:F2} мс, сравнений: {result.Comparisons}";
            UpdateTotalComparisons();
        }
        // Обработчики событий (вызываются из фоновых потоков) 

        private void UpdateTotalComparisons()
        {
            TotalComparisons = $"Общее число сравнений: {_sorter.TotalComparisons}";
        }

        private string FormatArray(int[] arr)
        {
            if (arr.Length <= 10)
                return string.Join(", ", arr);
            else
                return string.Join(", ", arr, 0, 5) + "...";
        }
    }
}

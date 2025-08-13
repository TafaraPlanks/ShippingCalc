using System;
using System.Windows.Input;
using ShippingCostCalculator.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ShippingCostCalculator.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ShippingCalculation _calculation = new();
        private bool _isDarkTheme;

        public double Distance
        {
            get => _calculation.Distance;
            set
            {
                if (_calculation.Distance != value)
                {
                    _calculation.Distance = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanCalculate));
                    OnPropertyChanged(nameof(CalculationResults));
                }
            }
        }

        public TruckType TruckType
        {
            get => _calculation.TruckType;
            set
            {
                if (_calculation.TruckType != value)
                {
                    _calculation.TruckType = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CalculationResults));
                }
            }
        }

        public double CargoWeight
        {
            get => _calculation.CargoWeight;
            set
            {
                if (_calculation.CargoWeight != value)
                {
                    _calculation.CargoWeight = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanCalculate));
                    OnPropertyChanged(nameof(CalculationResults));
                }
            }
        }

        public double DieselPrice
        {
            get => _calculation.DieselPrice;
            set
            {
                if (_calculation.DieselPrice != value)
                {
                    _calculation.DieselPrice = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CalculationResults));
                }
            }
        }

        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set
            {
                if (_isDarkTheme != value)
                {
                    _isDarkTheme = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool CanCalculate => Distance > 0 && CargoWeight > 0;

        public (double FuelCost, double BaseCost, double Surcharge, double TotalCost) CalculationResults
        {
            get
            {
                if (!CanCalculate) return (0, 0, 0, 0);

                return (
                    _calculation.CalculateFuelCost(),
                    _calculation.CalculateBaseCost(),
                    _calculation.CalculateSurcharge(),
                    _calculation.CalculateTotalCost()
                );
            }
        }

        public ICommand ResetCommand { get; }
        public ICommand ToggleThemeCommand { get; }

        public MainViewModel()
        {
            ResetCommand = new RelayCommand(Reset);
            ToggleThemeCommand = new RelayCommand(ToggleTheme);
        }

        private void Reset()
        {
            Distance = 0;
            TruckType = TruckType.Standard;
            CargoWeight = 0;
            DieselPrice = 1.55;
        }

        private void ToggleTheme()
        {
            IsDarkTheme = !IsDarkTheme;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute();

        public void Execute(object? parameter) => _execute();

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
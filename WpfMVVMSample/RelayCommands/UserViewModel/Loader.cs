using DAL.Interfaces;
using System;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfMVVMSample.ViewModels;

public sealed class Loader : ICommand
{
    private const string LOGMESSAGE = "{VarName} Items.Count = {VarValue}";

    private readonly ILogger<Loader> _logger;
    private readonly IUserRepository _userRepository;

    public Loader(ILogger<Loader> logger, IUserRepository userRepository)
    {
        _logger = logger;
        _userRepository = userRepository;
    }

    #region ICommand Members  

    public bool CanExecute(object? parameter)
    {
        return true;
    }

    public event EventHandler? CanExecuteChanged;

    public void Execute(object? parameter)
    {
        if (parameter is ListView l)
        {
            _logger.LogDebug(LOGMESSAGE, nameof(ListView), l.Items.Count);
            l.ItemsSource = _userRepository.GetUsers();
            _logger.LogDebug(LOGMESSAGE, nameof(ListView), l.Items.Count);
        }
        else
        {
            _logger.LogWarning("Le paramètre n'est pas de type {VarName}", nameof(ListView));
        }
    }

    #endregion
}

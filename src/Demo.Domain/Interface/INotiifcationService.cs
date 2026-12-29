using System;
using System.Collections.Generic;
using System.Text;

namespace Demo.Domain.Interface;

public interface INotificationService
{
    Task NotifyAllAsync(string message, CancellationToken cancellationToken = default);
}

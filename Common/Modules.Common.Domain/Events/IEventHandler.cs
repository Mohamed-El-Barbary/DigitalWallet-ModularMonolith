using System;
using System.Collections.Generic;
using System.Text;

namespace Modules.Common.Domain.Events;

public interface IEventHandler;

public interface IEventHandler<in TEvent> : IEventHandler where TEvent : IEvent
{
    Task HandleAsync(TEvent @event, CancellationToken cancellationToken);
}
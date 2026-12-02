bounty-console-menu-title = Консоль запросов
bounty-console-label-button-text = Распечатать этикетку
bounty-console-skip-button-text = Пропустить
bounty-console-time-label = Время: [color=orange]{ $time }[/color]
bounty-console-reward-label = Награда: [color=limegreen]${ $reward }[/color]
bounty-console-manifest-label = Манифест: [color=orange]{ $item }[/color]
bounty-console-manifest-entry =
    { $amount ->
        [1] { $item }
        *[other] { $item } x{ $amount }
    }
bounty-console-manifest-reward = Награда: ${ $reward }
bounty-console-description-label = [color=gray]{ $description }[/color]
bounty-console-claim-button-text = Взять заказ
bounty-console-claimed-by-none = никто
bounty-console-claimed-by-unknown = Неизвестно
bounty-console-claimed-by-label = Взяли заказ: { $claimers }
bounty-console-status-label = Статус: {$status ->
        [OnShuttle] [color=limegreen]На шаттле[/color]
        [Waiting] Ожидает выполнения
        [Undelivered] [color=orange]Не отправлен[/color]
        *[other] { $status }
    }
bounty-console-status = {$status ->
        [OnShuttle] На шаттле
        [Waiting] Ожидает выполнения
        [Undelivered] Не отправлен
        *[other] { $status }
    }
bounty-console-status-tooltip = {$status ->
    [OnShuttle] Заказ уже на шаттле и готов к доставке на торговую станцию.
    [Waiting] Заказ ожидает выполнения.
    [Undelivered] Заказ ещё не отправлен на выполнение.
    *[other] { $status }
    }
bounty-console-id-label = ID#{ $id }

bounty-console-flavor-left = Запросы, полученные от местных недобросовестных торговцев.
bounty-console-flavor-right = v1.4

bounty-manifest-header = [font size=14][bold]Официальный манифест запроса[/bold] (ID#{ $id })[/font]
bounty-manifest-list-start = Манифест:

bounty-console-tab-available-label = Доступные
bounty-console-tab-history-label = История
bounty-console-history-empty-label = История запросов не найдена
bounty-console-history-notice-completed-label = [color=limegreen]Выполнено[/color]
bounty-console-history-notice-skipped-label = [color=red]Пропущено[/color] { $id }

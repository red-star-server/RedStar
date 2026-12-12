# antag selection
roles-antag-changeling-name = Генокрад
roles-antag-changeling-objective = Умный хищник, приобретающий личности своих жертв.

# devour
changeling-devour-attempt-failed-cannot-devour = Мы не можем поглотить это!
changeling-devour-attempt-failed-already-devoured = Мы уже поглотили это тело!
changeling-devour-attempt-failed-devoured-recently = Это тело слишком изуродовано, его нельзя поглотить!
changeling-devour-attempt-failed-not-dead = Это тело ещё живо! Мы не можем его поглотить!
changeling-devour-attempt-failed-rotting = У этого трупа только гниющая биомасса.
changeling-devour-attempt-failed-protected = Биомасса этой жертвы защищена бронёй!
changeling-devour-attempt-failed-no-space = Мы превысили максимально допустимое количество личностей!

changeling-devour-begin-windup-self = Наша жуткая пасть раскрывается с неземным голодом.
changeling-devour-begin-windup-others = { CAPITALIZE(POSS-ADJ($user)) } жуткая пасть раскрывается с неземным голодом.
changeling-devour-begin-consume-self = Наша жуткая пасть глубоко впивается в жертву.
changeling-devour-begin-consume-others = { CAPITALIZE(POSS-ADJ($user)) } жуткая пасть глубоко впивается в жертву.
changeling-devour-consume-complete-self = Наша жуткая пасть скрывается, биомасса поглощена.
changeling-devour-consume-complete-others = { CAPITALIZE(POSS-ADJ($user)) } жуткая пасть прячется.

changeling-devour-doafter-windup = [color=red]Лицо { POSS-ADJ($user) } раскрывается, готовясь к пиршеству![/color]
changeling-devour-doafter = [color=red]{ CAPITALIZE(SUBJECT($user)) } впивается в плоть { $target }![/color]

# transformation
changeling-transform-attempt-self = Наши кости хрустят, мышцы рвутся, одна плоть превращается в другую.
changeling-transform-attempt-others = { CAPITALIZE(POSS-ADJ($user)) } кости хрустят, мышцы рвутся, тело превращается в другое.

changeling-transform-doafter = [color=red]Кожа { POSS-ADJ($user) } плавится, принимая иную форму.[/color]

# transformation BUI
changeling-transform-bui-select-entity = { $entity }
changeling-transform-bui-drop-identity-menu = Избавиться от поглощённой личности.
changeling-transform-bui-drop-identity-entity = Избавиться от { $entity }
changeling-transform-bui-drop-identity-entity-popup = Мы избавились от личности { $entity }.
changeling-transform-bui-drop-identity-cannot-drop = Мы не можем избавиться от текущей личности.

# voice mimicry
changeling-voice-mimic-window-title = Подражание голоса

# flesh clothing
changeling-flesh-clothing-removed-popop = { CAPITALIZE(THE($item)) } распадается на мясистые куски!
changeling-flesh-clothing-examine-wearer = [color=crimson]Этот предмет замаскированная часть вашего тела. Он исчезнет, если вы его снимете![/color]
changeling-flesh-clothing-alert-name = Одежда из плоти
changeling-flesh-clothing-alert-desc = Нажмите, чтобы переключить имитацию одежды.

# biodegrade
changeling-biodegrade-used-popup = { CAPITALIZE(THE($user)) } извергает кислоту на { POSS-ADJ($user) } { $restraint }!
changeling-biodegrade-used-popup-self = Мы извергаем кислоту на { $restraint }!

# last resort
changeling-takeover-not-dead = Это тело не мертво! Мы не можем заразить его.
changeling-takeover-is-changeling = Это тело отвергает наши попытки завладеть им!
changeling-takeover-start-others = { CAPITALIZE(THE($user)) } начинает залезать в тело!
changeling-takeover-doafter = [color=red]{ CAPITALIZE(SUBJECT($user)) } забирается внутрь { $target }![/color]

# stings
changeling-sting-success = Мы незаметно жалим { THE($target) }!
changeling-sting-hemotoxin = Вы чувствуете резкую боль в груди!

# mindshield
changeling-fake-mindshield-enabled = Мы излучаем сигналы, имитирующие защиту разума.
changeling-fake-mindshield-disabled = Мы прекращаем излучать сигналы, имитирующие защиту разума.

# chemicals
changeling-not-enough-chemicals = У нас недостаточно химикатов.

# fleshtomb
changeling-fleshtomb-not-dead = Мы можем поместить в плотяной кокон только труп.

# rapid recovery
changeling-rapid-recovery-dead = Мы недостаточно сильны.
changeling-rapid-recovery-in-horror-form = В этой форме мы и так быстро восстанавливаемся.

# adaptive camouflage
changeling-adaptive-camouflage-in-horror-form = Нам незачем прятаться!

# other
changeling-action-fail-generic = Мы не можем сделать это прямо сейчас.
changeling-action-fail-on-fire = Мы не можем сделать это, пока горим!
changeling-paused-map-name = Карта хранения личностей генокрада
changeling-cocoon-success = Мы запечатываем { $target } в плотяную гробницу.
changeling-cocoon-doafter = [color=red]{ CAPITALIZE(SUBJECT($user)) } покрывает { $target } плотяной массой![/color]
changeling-rapid-recovery-doafter = [color=red]{ CAPITALIZE(POSS-ADJ($user)) } плоть извивается и содрогается! [/color]

# horror transformation
changeling-horror-alert-time-name = Оставшееся время
changeling-horror-alert-time-desc = Когда счётчик достигнет нуля, наши силы иссякнут.
changeling-horror-force-transform-self = Наши силы иссякли, и мы больше не можем поддерживать эту форму.
changeling-horror-force-transform-others = Плоть { $user } быстро сморщивается и отмирает.
changeling-horror-transform-fail = У нас недостаточно запасённой ДНК, чтобы раскрыть свою истинную форму.

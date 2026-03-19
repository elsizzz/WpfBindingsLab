using System.Collections.Generic;

namespace LocalizationLibrary
{
    internal static class TranslationsRepository
    {
        public static Dictionary<string, IReadOnlyDictionary<string, string>> Create()
        {
            return new Dictionary<string, IReadOnlyDictionary<string, string>>
            {
                ["ru"] = new Dictionary<string, string>
                {
                    ["Main.WindowTitle"] = "Лабораторная работа: MVVM и привязки",
                    ["Main.LanguageLabel"] = "Язык:",
                    ["Main.ShowMessageButton"] = "Показать локализованное сообщение",
                    ["Tabs.DefaultBinding"] = "Привязка по умолчанию",
                    ["Tabs.TwoWayBinding"] = "Двухсторонняя привязка",
                    ["Tabs.OneTimeBinding"] = "Одноразовая привязка",
                    ["Tabs.OneWayBinding"] = "Односторонняя привязка",
                    ["Tabs.Triggers"] = "Триггеры",
                    ["Default.Title"] = "Привязка по умолчанию (Mode не указан)",
                    ["Default.Description"] = "Для TextBox по умолчанию используется TwoWay, для TextBlock, Slider и CheckBox - OneWay.",
                    ["Default.TextLabel"] = "Текст:",
                    ["Default.NumberLabel"] = "Число:",
                    ["Default.FlagLabel"] = "Флаг:",
                    ["Default.FlagContent"] = "Включено",
                    ["Default.SliderLabel"] = "Слайдер:",
                    ["TwoWay.Title"] = "Двухсторонняя привязка (TwoWay)",
                    ["TwoWay.UserNameLabel"] = "Имя (TextBox, TwoWay):",
                    ["TwoWay.UserNameMirrorDescription"] = "То же UserName (TextBlock, OneWay, только чтение):",
                    ["TwoWay.AgeLabel"] = "Возраст (Slider):",
                    ["TwoWay.AgeDisplayFormat"] = "Возраст: {0} лет",
                    ["TwoWay.ActiveCheckBoxText"] = "Активен (IsActive)",
                    ["TwoWay.IsActiveDisplayFormat"] = "IsActive = {0}",
                    ["OneTime.Title"] = "Одноразовая привязка (OneTime)",
                    ["OneTime.Description"] = "Значение передается только при загрузке. Изменения в ViewModel после этого не отображаются.",
                    ["OneTime.TextBoxLabel"] = "TextBox привязан к InitialValue с Mode=OneTime:",
                    ["OneTime.HintText"] = "Если вводить текст в TextBox, интерфейс больше не получает обновления из ViewModel. Изменение InitialValue после загрузки тоже не попадет на экран.",
                    ["OneWay.Title"] = "Односторонняя привязка (OneWay)",
                    ["OneWay.Description"] = "CurrentTime обновляется таймером каждую секунду. Интерфейс получает изменения только от источника (ViewModel к View).",
                    ["OneWay.CurrentTimeLabel"] = "Текущее время:",
                    ["Triggers.Title"] = "Триггеры",
                    ["Triggers.PropertyTriggerDescription"] = "1. PropertyTrigger: кнопка меняет цвет при наведении курсора (IsMouseOver).",
                    ["Triggers.HoverButtonText"] = "Наведи курсор",
                    ["Triggers.DataTriggerDescription"] = "2. DataTrigger: текст меняется при выполнении условия (CheckBox IsChecked).",
                    ["Triggers.ConditionCheckBoxText"] = "Включить условие",
                    ["Triggers.ConditionOffText"] = "Условие выключено",
                    ["Triggers.ConditionOnText"] = "Условие включено!",
                    ["Triggers.ConditionHintText"] = "(Текст и стиль зависят от состояния CheckBox.)",
                    ["Triggers.EventTriggerDescription"] = "3. EventTrigger: анимация при нажатии кнопки.",
                    ["Triggers.AnimatedButtonText"] = "Нажми для анимации",
                    ["Runtime.MessageTitle"] = "Локализованное сообщение",
                    ["Runtime.MessageText"] = "Язык интерфейса был динамически применен через внешнюю библиотеку классов."
                },
                ["en"] = new Dictionary<string, string>
                {
                    ["Main.WindowTitle"] = "Lab work: MVVM and bindings",
                    ["Main.LanguageLabel"] = "Language:",
                    ["Main.ShowMessageButton"] = "Show localized message",
                    ["Tabs.DefaultBinding"] = "Default binding",
                    ["Tabs.TwoWayBinding"] = "Two-way binding",
                    ["Tabs.OneTimeBinding"] = "One-time binding",
                    ["Tabs.OneWayBinding"] = "One-way binding",
                    ["Tabs.Triggers"] = "Triggers",
                    ["Default.Title"] = "Default binding (Mode is not specified)",
                    ["Default.Description"] = "For TextBox the default mode is TwoWay, while for TextBlock, Slider and CheckBox it is OneWay.",
                    ["Default.TextLabel"] = "Text:",
                    ["Default.NumberLabel"] = "Number:",
                    ["Default.FlagLabel"] = "Flag:",
                    ["Default.FlagContent"] = "Enabled",
                    ["Default.SliderLabel"] = "Slider:",
                    ["TwoWay.Title"] = "Two-way binding (TwoWay)",
                    ["TwoWay.UserNameLabel"] = "Name (TextBox, TwoWay):",
                    ["TwoWay.UserNameMirrorDescription"] = "The same UserName (TextBlock, OneWay, read-only):",
                    ["TwoWay.AgeLabel"] = "Age (Slider):",
                    ["TwoWay.AgeDisplayFormat"] = "Age: {0} years",
                    ["TwoWay.ActiveCheckBoxText"] = "Active (IsActive)",
                    ["TwoWay.IsActiveDisplayFormat"] = "IsActive = {0}",
                    ["OneTime.Title"] = "One-time binding (OneTime)",
                    ["OneTime.Description"] = "The value is transferred only once when the control is loaded. Changes in the ViewModel after that are not displayed.",
                    ["OneTime.TextBoxLabel"] = "TextBox is bound to InitialValue with Mode=OneTime:",
                    ["OneTime.HintText"] = "If you type in the TextBox, the UI does not receive further updates from the ViewModel. Changes to InitialValue after loading also do not appear on screen.",
                    ["OneWay.Title"] = "One-way binding (OneWay)",
                    ["OneWay.Description"] = "CurrentTime is updated by a timer every second. The UI receives updates only from the source (ViewModel to View).",
                    ["OneWay.CurrentTimeLabel"] = "Current time:",
                    ["Triggers.Title"] = "Triggers",
                    ["Triggers.PropertyTriggerDescription"] = "1. PropertyTrigger: the button changes color when the mouse is over it (IsMouseOver).",
                    ["Triggers.HoverButtonText"] = "Hover over me",
                    ["Triggers.DataTriggerDescription"] = "2. DataTrigger: the text changes when the condition is met (CheckBox IsChecked).",
                    ["Triggers.ConditionCheckBoxText"] = "Enable condition",
                    ["Triggers.ConditionOffText"] = "Condition is disabled",
                    ["Triggers.ConditionOnText"] = "Condition is enabled!",
                    ["Triggers.ConditionHintText"] = "(The text and style depend on the CheckBox state.)",
                    ["Triggers.EventTriggerDescription"] = "3. EventTrigger: button animation on click.",
                    ["Triggers.AnimatedButtonText"] = "Click for animation",
                    ["Runtime.MessageTitle"] = "Localized message",
                    ["Runtime.MessageText"] = "The interface language was applied dynamically through an external class library."
                }
            };
        }
    }
}

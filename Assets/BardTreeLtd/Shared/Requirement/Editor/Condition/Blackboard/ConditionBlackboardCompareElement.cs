#if UNITY_EDITOR
using System.Collections.Generic;
using BardTreeLtd.Shared.Agent;
using BardTreeLtd.Shared.Requirements.Conditions.Blackboard;
using BardTreeLtd.Shared.Utils.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace BardTreeLtd.Shared.Requirements.Editor.Conditions.Blackboard
{
    internal static class ConditionBlackboardCompareElement
    {
        static readonly string[] ValueTypeOptions =
        {
            BlackboardValueType.Bool.ToString(),
            BlackboardValueType.Int.ToString(),
            BlackboardValueType.Float.ToString(),
            BlackboardValueType.String.ToString(),
        };

        public static VisualElement Create(ConditionBlackboardCompare condition, VisualElement parent = null)
        {
            EnsureSupportedOperator(condition);

            var container = BlackboardConditionElementBase.CreateContainer("Blackboard Compare");
            container.style.marginTop = 4;
            container.style.paddingLeft = 8;
            container.style.paddingRight = 8;
            container.style.paddingTop = 6;
            container.style.paddingBottom = 8;
            container.style.borderLeftWidth = 2;
            container.style.borderLeftColor = new UnityEngine.Color(0.23f, 0.48f, 0.78f, 1f);
            container.style.backgroundColor = new UnityEngine.Color(0.15f, 0.15f, 0.17f, 0.35f);

            var settingsRow = CreateRow();
            var valuesRow = CreateRow();
            var dynamicSection = new VisualElement();
            dynamicSection.style.marginTop = 6;
            dynamicSection.style.paddingLeft = 6;
            dynamicSection.style.paddingRight = 6;
            dynamicSection.style.paddingTop = 6;
            dynamicSection.style.paddingBottom = 6;
            dynamicSection.style.backgroundColor = new UnityEngine.Color(0.1f, 0.1f, 0.12f, 0.35f);

            settingsRow.Add(BlackboardConditionElementBase.CreateScopeDropdown(condition.scope, value =>
            {
                condition.scope = value;
                BlackboardConditionElementBase.SaveWithoutRebuild(condition);
            }));

            settingsRow.Add(BlackboardConditionElementBase.CreateKeyField(condition.key, value =>
            {
                condition.key = value;
                BlackboardConditionElementBase.SaveWithoutRebuild(condition);
            }));

            DropdownField operatorDropdown = null;
            operatorDropdown = DropdownElements.CreateDropdownElement(condition.comparisonOperator.ToString(), GetOperatorOptions(condition.valueType), callback =>
            {
                if (System.Enum.TryParse(callback.newValue, out BlackboardComparisonOperator nextOperator))
                {
                    condition.comparisonOperator = nextOperator;
                    EnsureSupportedOperator(condition);
                    UpdateOperatorDropdown(operatorDropdown, condition);
                    BlackboardConditionElementBase.SaveWithoutRebuild(condition);
                    RebuildDynamicSection(dynamicSection, condition, parent);
                }
            }, "Operator");

            valuesRow.Add(DropdownElements.CreateDropdownElement(condition.valueType.ToString(), ValueTypeOptions, callback =>
            {
                if (System.Enum.TryParse(callback.newValue, out BlackboardValueType nextValueType))
                {
                    condition.valueType = nextValueType;
                    EnsureSupportedOperator(condition);
                    UpdateOperatorDropdown(operatorDropdown, condition);
                    BlackboardConditionElementBase.SaveWithoutRebuild(condition);
                    RebuildDynamicSection(dynamicSection, condition, parent);
                }
            }, "Value Type"));

            valuesRow.Add(operatorDropdown);

            StretchRowChildren(settingsRow);
            StretchRowChildren(valuesRow);

            container.Add(settingsRow);
            container.Add(valuesRow);
            RebuildDynamicSection(dynamicSection, condition, parent);
            container.Add(dynamicSection);

            return container;
        }

        static void RebuildDynamicSection(VisualElement dynamicSection, ConditionBlackboardCompare condition, VisualElement parent)
        {
            dynamicSection.Clear();

            if (!IsOperatorSupported(condition))
            {
                dynamicSection.Add(HelpBoxElements.Create($"Operator '{condition.comparisonOperator}' is not supported for {condition.valueType} values.", HelpBoxMessageType.Warning));
                return;
            }

            if (condition.comparisonOperator == BlackboardComparisonOperator.Exists)
            {
                dynamicSection.Add(HelpBoxElements.Create("Checks whether the blackboard key exists, regardless of value type.", HelpBoxMessageType.Info));
                return;
            }

            switch (condition.valueType)
            {
                case BlackboardValueType.Bool:
                    dynamicSection.Add(Element.CreateToggle(condition.boolValue, callback =>
                    {
                        condition.boolValue = callback.newValue;
                        BlackboardConditionElementBase.SaveWithoutRebuild(condition);
                    }, "Value"));
                    return;
                case BlackboardValueType.Int:
                    dynamicSection.Add(CreateIntFields(condition, parent));
                    return;
                case BlackboardValueType.Float:
                    dynamicSection.Add(CreateFloatFields(condition, parent));
                    return;
                case BlackboardValueType.String:
                    dynamicSection.Add(CreateStringFields(condition, parent));
                    return;
            }
        }

        static VisualElement CreateIntFields(ConditionBlackboardCompare condition, VisualElement parent)
        {
            var row = CreateSingleLineRow();
            row.Add(NumberElements.CreateIntElement(condition.intValue, GetPrimaryLabel(condition.comparisonOperator), callback =>
            {
                condition.intValue = callback.newValue;
                BlackboardConditionElementBase.SaveWithoutRebuild(condition);
            }));

            if (condition.comparisonOperator == BlackboardComparisonOperator.Within)
            {
                row.Add(NumberElements.CreateIntElement(condition.secondaryIntValue, "Max", callback =>
                {
                    condition.secondaryIntValue = callback.newValue;
                    BlackboardConditionElementBase.SaveWithoutRebuild(condition);
                }));
            }

            StretchDynamicRowChildren(row);
            return row;
        }

        static VisualElement CreateFloatFields(ConditionBlackboardCompare condition, VisualElement parent)
        {
            var row = CreateSingleLineRow();
            row.Add(NumberElements.CreateFloatElement(condition.floatValue, GetPrimaryLabel(condition.comparisonOperator), callback =>
            {
                condition.floatValue = callback.newValue;
                BlackboardConditionElementBase.SaveWithoutRebuild(condition);
            }));

            if (condition.comparisonOperator == BlackboardComparisonOperator.Within)
            {
                row.Add(NumberElements.CreateFloatElement(condition.secondaryFloatValue, "Max", callback =>
                {
                    condition.secondaryFloatValue = callback.newValue;
                    BlackboardConditionElementBase.SaveWithoutRebuild(condition);
                }));
            }

            StretchDynamicRowChildren(row);
            return row;
        }

        static VisualElement CreateStringFields(ConditionBlackboardCompare condition, VisualElement parent)
        {
            var content = new VisualElement();
            content.Add(TextElements.CreateTextField(condition.stringValue, "Value", callback =>
            {
                condition.stringValue = callback.newValue;
                BlackboardConditionElementBase.SaveWithoutRebuild(condition);
            }));

            if (condition.comparisonOperator == BlackboardComparisonOperator.Matches)
            {
                content.Add(HelpBoxElements.Create("Matches performs a case-insensitive substring check.", HelpBoxMessageType.Info));
            }

            return content;
        }

        static VisualElement CreateRow()
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.flexWrap = Wrap.Wrap;
            row.style.marginTop = 4;
            return row;
        }

        static VisualElement CreateSingleLineRow()
        {
            var row = CreateRow();
            row.style.flexWrap = Wrap.NoWrap;
            return row;
        }

        static void StretchRowChildren(VisualElement row)
        {
            foreach (var child in row.Children())
            {
                child.style.flexGrow = 1;
                child.style.minWidth = 180;
                child.style.marginRight = 8;
                child.style.marginBottom = 6;
            }
        }

        static void StretchDynamicRowChildren(VisualElement row)
        {
            foreach (var child in row.Children())
            {
                child.style.flexGrow = 1;
                child.style.flexShrink = 1;
                child.style.minWidth = 120;
                child.style.marginRight = 8;
                child.style.marginBottom = 6;
            }
        }

        static void EnsureSupportedOperator(ConditionBlackboardCompare condition)
        {
            if (!IsOperatorSupported(condition))
            {
                condition.comparisonOperator = condition.valueType == BlackboardValueType.String
                    ? BlackboardComparisonOperator.Matches
                    : BlackboardComparisonOperator.Equals;
            }
        }

        static void UpdateOperatorDropdown(DropdownField operatorDropdown, ConditionBlackboardCompare condition)
        {
            operatorDropdown.choices = GetOperatorOptions(condition.valueType);
            operatorDropdown.SetValueWithoutNotify(condition.comparisonOperator.ToString());
        }

        static List<string> GetOperatorOptions(BlackboardValueType valueType)
        {
            switch (valueType)
            {
                case BlackboardValueType.Bool:
                    return new List<string>
                    {
                        BlackboardComparisonOperator.Exists.ToString(),
                        BlackboardComparisonOperator.Equals.ToString(),
                    };
                case BlackboardValueType.Int:
                case BlackboardValueType.Float:
                    return new List<string>
                    {
                        BlackboardComparisonOperator.Exists.ToString(),
                        BlackboardComparisonOperator.Equals.ToString(),
                        BlackboardComparisonOperator.Within.ToString(),
                        BlackboardComparisonOperator.Above.ToString(),
                        BlackboardComparisonOperator.LessThan.ToString(),
                    };
                case BlackboardValueType.String:
                    return new List<string>
                    {
                        BlackboardComparisonOperator.Exists.ToString(),
                        BlackboardComparisonOperator.Equals.ToString(),
                        BlackboardComparisonOperator.Matches.ToString(),
                    };
                default:
                    return new List<string>
                    {
                        BlackboardComparisonOperator.Exists.ToString(),
                    };
            }
        }

        static bool IsOperatorSupported(ConditionBlackboardCompare condition)
        {
            switch (condition.comparisonOperator)
            {
                case BlackboardComparisonOperator.Exists:
                    return true;
                case BlackboardComparisonOperator.Equals:
                    return true;
                case BlackboardComparisonOperator.Matches:
                    return condition.valueType == BlackboardValueType.String;
                case BlackboardComparisonOperator.Within:
                case BlackboardComparisonOperator.Above:
                case BlackboardComparisonOperator.LessThan:
                    return condition.valueType == BlackboardValueType.Int || condition.valueType == BlackboardValueType.Float;
                default:
                    return false;
            }
        }

        static string GetPrimaryLabel(BlackboardComparisonOperator comparisonOperator)
        {
            switch (comparisonOperator)
            {
                case BlackboardComparisonOperator.Within:
                    return "Min";
                default:
                    return "Value";
            }
        }
    }
}
#endif

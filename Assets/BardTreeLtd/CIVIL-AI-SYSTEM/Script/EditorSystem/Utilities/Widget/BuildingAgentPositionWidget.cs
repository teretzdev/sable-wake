#if UNITY_EDITOR
using BardTreeLtd.CivilAiSystem.Behaviours;
using BardTreeLtd.CivilAiSystem.Civil.Building;
using BardTreeLtd.Shared.Module;
using BardTreeLtd.Shared.Utils.Base;
using BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Elements;
using BardTreeLtd.CivilAiSystem.EditorSystem.Text;
using BardTreeLtd.CivilAiSystem.Module.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BardTreeLtd.CivilAiSystem.EditorSystem.Utilities.Widget
{
    public static class BuildingPositionWidget
    {
        public static ListView Create(
            IAgentPositionService service,
            string dropdownText,
            string dropdownTooltip,
            string outOfText,
            string outOfTooltip,
            IAgentPosition newObjectTemplate,
            UnityEngine.Object owner = null
        )
        {

            Func<VisualElement> makeItem = () =>
            {
                var box = new VisualElement();
                return box;
            };

            Action<VisualElement, int> bindItem = (e, i) =>
            {
                IAgentPosition[] positions = service.Get();

                if (positions == null || positions.Length < i + 1)
                    return;

                IAgentPosition position = positions[i];

                CreateRow(e, position);
            };

            var table = new ListView()
            {
                reorderable = true,
                reorderMode = ListViewReorderMode.Simple,
                itemsSource = service.Get(),
                selectionType = SelectionType.Multiple,
                makeItem = makeItem,
                bindItem = bindItem,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                showAddRemoveFooter = true,
            };

            table.itemsRemoved += (items) => {

                var positions = service.Get();

                List<IAgentPosition> list = new List<IAgentPosition>();

                foreach (var entry in items)
                {
                    var entity = positions[entry];
                    if (entity != null)
                        list.Add(entity);
                }

                service.Remove(list.ToArray());
                EditorChangeRecorder.MarkChanged(owner);
            };

            table.itemsAdded += (items) => {
                IAgentPosition position = ObjectManipulation.CopyObject(newObjectTemplate, new string[] { "buildingService" });

                service.Add(new IAgentPosition[1] { position });
                EditorChangeRecorder.MarkChanged(owner);
            };

            void CreateRow(VisualElement element, IAgentPosition position = null)
            {
                element.Clear();
                element.AddStyleSheets("Inspector/stylesheet.uss");

                var rowContainer = new VisualElement();
                rowContainer.AddClasses("rowLayout");

                bool isWork = position.Get().GetRoleType() == POSITION_TYPE.WORK;
                IBehaviourNodeRepository repository = isWork ? JobRoleResolver.LoadWorkRepository() : null;
                JobRoleOption[] roleOptions = isWork ? JobRoleResolver.GetOptions(repository) : new JobRoleOption[0];
                string[] options = JobRoleResolver.GetOptionNames(roleOptions);

                int role = position == null ? 0 : position.Get().GetRole();
                int positionFilled = position == null ? 0 : position.Filled();
                int positionMax = position == null ? 0 : position.Max();

                if (options == null)
                {
                    rowContainer.Add(HelpBoxElements.CreateMissingBehaviourTree("Work"));
                    element.Add(rowContainer);
                    return;
                }

                var notices = new List<VisualElement>();

                if (isWork && position != null)
                    role = ApplyRoleResolution(position, repository, notices);

                StampSlotId(position, notices);

                var dropdownElement = Element.CreateDropDownField(
                    role,
                    dropdownText,
                    options,
                    callback =>
                    {
                        var enumValue = callback.newValue;
                        for (int i = 0; i < options.Length; i++)
                        {
                            if (enumValue == options[i])
                                position.Get().SetRoleId(roleOptions[i].Id, i);
                        }

                        EditorChangeRecorder.MarkChanged(owner);
                    },
                    dropdownTooltip
                );
                dropdownElement.AddStyleSheets("Inspector/stylesheet.uss");
                dropdownElement.AddClasses("buildingPositionWidgetDropdown");

                rowContainer.Add(dropdownElement);

                var outOfElement = OutOfElement.CreateOutOfElement(
                    positionFilled,
                    positionMax,
                    false,
                    true,
                    outOfText,
                    outOfTooltip,
                    null,
                    callback => {
                        position.SetSpace(callback.newValue);
                        EditorChangeRecorder.MarkChanged(owner);
                    }
                );
                outOfElement.AddStyleSheets("Inspector/stylesheet.uss");
                outOfElement.AddClasses("buildingPositionWidgetSlots");

                rowContainer.Add(outOfElement);

                element.Add(rowContainer);

                foreach (var notice in notices)
                    element.Add(notice);

                if (position?.Get()?.GetRoleType() == POSITION_TYPE.WORK)
                {
                    element.Add(CreateWorkShiftControls(position, owner));
                }
            }

            // The int -> id upconversion happens here and nowhere else, because this is the one
            // place that knows which repository the author is actually working in. OnValidate
            // would fire on import and on every domain reload, dirtying scenes nobody opened;
            // the runtime resolver heals in memory only and never writes.
            int ApplyRoleResolution(IAgentPosition position, IBehaviourNodeRepository repository, List<VisualElement> notices)
            {
                var data = position.Get();
                var resolution = JobRoleResolver.Resolve(repository, data.GetRoleId(), data.GetRole());
                string repositoryName = JobRoleResolver.ActiveWorkRepositoryName();

                switch (resolution.Status)
                {
                    case JobRoleStatus.HealedFromIndex:
                        if (!Application.isPlaying)
                        {
                            data.SetRoleId(resolution.Id, resolution.Index);
                            EditorChangeRecorder.MarkChanged(owner);
                        }

                        notices.Add(HelpBoxElements.CreateJobRoleHealedInfo(resolution.Name));
                        break;

                    case JobRoleStatus.MissingId:
                        notices.Add(HelpBoxElements.CreateJobRoleMissingWarning(repositoryName));
                        break;

                    case JobRoleStatus.IndexOutOfRange:
                        notices.Add(HelpBoxElements.CreateJobRoleIndexOutOfRangeWarning(data.GetRole(), resolution.Count, repositoryName));
                        break;
                }

                return resolution.Index < 0 ? 0 : resolution.Index;
            }

            // Slot ids are minted the first time a building's positions are drawn, so anything
            // pointing at a slot -- a bespoke agent, a save -- has something stable to name.
            void StampSlotId(IAgentPosition position, List<VisualElement> notices)
            {
                if (position == null)
                    return;

                if (!Application.isPlaying && !position.HasId())
                {
                    position.GetId();
                    EditorChangeRecorder.MarkChanged(owner);
                }

                if (position.HasId() && CountSlotsWithId(position.GetId()) > 1)
                    notices.Add(HelpBoxElements.CreateDuplicateAgentPositionIdWarning());
            }

            int CountSlotsWithId(string slotId)
            {
                var positions = service.Get();

                if (positions == null)
                    return 0;

                int count = 0;

                foreach (var candidate in positions)
                {
                    if (candidate != null && candidate.HasId() && candidate.GetId() == slotId)
                        count++;
                }

                return count;
            }

            return table;
        }

        static VisualElement CreateWorkShiftControls(IAgentPosition position, UnityEngine.Object owner)
        {
            var container = new VisualElement();
            container.AddStyleSheets("Inspector/stylesheet.uss");
            container.AddClasses("ident01");

            var positionData = position.Get();
            var timeWindow = positionData.GetTimeWindow();
            bool hasShift = timeWindow != null;

            var toggle = Element.CreateToggle(
                hasShift,
                BuildingText.WORK_SHIFT_TITLE,
                callback =>
                {
                    if (callback.newValue)
                    {
                        positionData.SetTimeWindow(new TimeWindow(800, 1700));
                        container.Add(BuildShiftSliders(positionData.GetTimeWindow(), owner));
                    }
                    else
                    {
                        positionData.SetTimeWindow(null);
                        var existing = container.Q("shiftSliders");
                        if (existing != null)
                            container.Remove(existing);
                    }

                    EditorChangeRecorder.MarkChanged(owner);
                },
                BuildingText.WORK_SHIFT_TOOLTIP
            );
            container.Add(toggle);

            if (hasShift)
                container.Add(BuildShiftSliders(timeWindow, owner));

            return container;
        }

        static VisualElement BuildShiftSliders(TimeWindow timeWindow, UnityEngine.Object owner)
        {
            var shiftContainer = new VisualElement();
            shiftContainer.name = "shiftSliders";
            shiftContainer.AddClasses("ident01");

            var startSlider = new Slider()
            {
                label = BuildingText.WORK_SHIFT_START,
                tooltip = BuildingText.WORK_SHIFT_START_TOOLTIP,
                highValue = 2400,
                lowValue = 0,
                value = timeWindow.GetStartTime(),
                showInputField = true
            };
            startSlider.RegisterValueChangedCallback(callback =>
            {
                timeWindow.SetStartTime((int)callback.newValue);
                EditorChangeRecorder.MarkChanged(owner);
            });
            shiftContainer.Add(startSlider);

            var endSlider = new Slider()
            {
                label = BuildingText.WORK_SHIFT_END,
                tooltip = BuildingText.WORK_SHIFT_END_TOOLTIP,
                highValue = 2400,
                lowValue = 0,
                value = timeWindow.GetEndTime(),
                showInputField = true
            };
            endSlider.RegisterValueChangedCallback(callback =>
            {
                timeWindow.SetEndTime((int)callback.newValue);
                EditorChangeRecorder.MarkChanged(owner);
            });
            shiftContainer.Add(endSlider);

            return shiftContainer;
        }

        public static string[] GetWorkOptions()
        {
            return JobRoleResolver.GetOptionNames(JobRoleResolver.GetWorkOptions());
        }
    }
}
#endif

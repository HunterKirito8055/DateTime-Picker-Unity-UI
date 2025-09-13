using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kirito_Solutions
{
    /// <summary>
    /// DateTimePicker: Calendar + time pickers with AM/PM support.
    /// Attach to a Panel. Wire UI in inspector or let it create basic controls automatically.
    /// Use Show(...) to present initial date/time. Subscribe to OnDateTimeSelected.
    /// </summary>
    public class DateTimePicker : MonoBehaviour
    {
        [Header("Calendar UI")]
        public TextMeshProUGUI monthYearLabel;
        public Button prevMonthButton;
        public Button nextMonthButton;
        public RectTransform daysGridContainer; // should use GridLayoutGroup for nice layout
        public GameObject dayButtonPrefab; // prefab with DateButton component
        [Tooltip("Columns in calendar grid (7 for Sun-Sat)")]
        public int daysGridColumns = 7;

        [Header("Time UI")]
        public TMP_Dropdown hourDropdown; // if null, created at runtime
        public TMP_Dropdown minuteDropdown; // if null, created at runtime
        public Toggle use24HourToggle; // if null, created at runtime
        public TMP_Dropdown amPmDropdown; // only used when 12-hour mode (values: "AM","PM")

        [Header("Control Buttons")]
        public Button confirmButton;
        public Button cancelButton;

        [Header("Behavior")]
        [Tooltip("First day of week in calendar grid (Sunday=0, Monday=1)")]
        public DayOfWeek firstDayOfWeek = DayOfWeek.Sunday;

        [Tooltip("If true picker hides itself on confirm/cancel.")]
        public bool hideOnClose = true;

        [Tooltip("Which DateTimeKind to return on confirm (Local/UTC)")]
        public DateTimeKind outputDateTimeKind = DateTimeKind.Local;

        // Events
        public event Action<DateTime> OnDateTimeSelected;

        public event Action OnCancelled;

        // Internal state
        private DateTime displayedMonth; // first day of month currently shown (year+month used)
        private DateTime selectedDateTime;
        private DateTime minSelectableDate = DateTime.MinValue;
        private DateTime maxSelectableDate = DateTime.MaxValue;

        private readonly List<DateButton> activeDayButtons = new List<DateButton>();
        private bool isInitialized = false;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void OnDestroy()
        {
            // cleanup listeners
            if (prevMonthButton != null) prevMonthButton.onClick.RemoveListener(OnPrevMonthClicked);
            if (nextMonthButton != null) nextMonthButton.onClick.RemoveListener(OnNextMonthClicked);
            if (confirmButton != null) confirmButton.onClick.RemoveListener(OnConfirmClicked);
            if (cancelButton != null) cancelButton.onClick.RemoveListener(OnCancelClicked);
            if (use24HourToggle != null) use24HourToggle.onValueChanged.RemoveListener(OnUse24HourModeChanged);
            if (hourDropdown != null) hourDropdown.onValueChanged.RemoveListener(_ => { });
            if (minuteDropdown != null) minuteDropdown.onValueChanged.RemoveListener(_ => { });
            if (amPmDropdown != null) amPmDropdown.onValueChanged.RemoveListener(_ => { });
        }

        /// <summary>
        /// Ensure UI wiring and create fallback controls if necessary.
        /// </summary>
        public void EnsureInitialized()
        {
            if (isInitialized) return;

            // buttons
            if (prevMonthButton != null) prevMonthButton.onClick.AddListener(OnPrevMonthClicked);
            if (nextMonthButton != null) nextMonthButton.onClick.AddListener(OnNextMonthClicked);
            if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirmClicked);
            if (cancelButton != null) cancelButton.onClick.AddListener(OnCancelClicked);

            // create missing time controls automatically (simple default)
            if (hourDropdown == null || minuteDropdown == null || use24HourToggle == null || amPmDropdown == null)
                CreateSimpleTimeControlsIfMissing();

            // wire toggle callback
            if (use24HourToggle != null)
                use24HourToggle.onValueChanged.AddListener(OnUse24HourModeChanged);

            displayedMonth = DateTime.Now;
            isInitialized = true;
        }

        private void CreateSimpleTimeControlsIfMissing()
        {
            // container for time controls
            var timeContainer = new GameObject("TimeControls", typeof(RectTransform));
            timeContainer.transform.SetParent(transform, false);
            var rt = timeContainer.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);

            if (hourDropdown == null)
            {
                var go = CreateDropdown("HourDropdown", timeContainer.transform);
                hourDropdown = go.GetComponent<TMP_Dropdown>();
            }

            if (minuteDropdown == null)
            {
                var go = CreateDropdown("MinuteDropdown", timeContainer.transform);
                minuteDropdown = go.GetComponent<TMP_Dropdown>();
            }

            if (amPmDropdown == null)
            {
                var go = CreateDropdown("AMPMDropdown", timeContainer.transform);
                amPmDropdown = go.GetComponent<TMP_Dropdown>();
            }
            amPmDropdown.ClearOptions();
            amPmDropdown.AddOptions(new List<string> { "AM", "PM" });

            if (use24HourToggle == null)
            {
                var toggleGO = new GameObject("Use24HourToggle", typeof(RectTransform), typeof(Toggle), typeof(Image));
                toggleGO.transform.SetParent(timeContainer.transform, false);
                use24HourToggle = toggleGO.GetComponent<Toggle>();
                // optional label:
                var labelGO = new GameObject("Label", typeof(RectTransform));
                labelGO.transform.SetParent(toggleGO.transform, false);
                var text = labelGO.AddComponent<TextMeshProUGUI>();
                text.text = "24h";
                text.fontSize = 14;
                text.color = Color.black;
            }

            // populate hour/minute options
            PopulateHourDropdown();
            PopulateMinuteDropdown();
        }

        private GameObject CreateDropdown(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TMP_Dropdown), typeof(Image));
            go.transform.SetParent(parent, false);
            var dd = go.GetComponent<TMP_Dropdown>();
            dd.ClearOptions();
            return go;
        }

        private void PopulateHourDropdown()
        {
            if (hourDropdown == null) return;

            hourDropdown.ClearOptions();
            if (use24HourToggle != null && use24HourToggle.isOn)
            {
                // 0-23
                var opts = new List<string>();
                for (int h = 0; h < 24; h++) opts.Add(h.ToString("D2"));
                hourDropdown.AddOptions(opts);
            }
            else
            {
                // 1-12
                var opts = new List<string>();
                for (int h = 1; h <= 12; h++) opts.Add(h.ToString("D2"));
                hourDropdown.AddOptions(opts);
            }
        }

        private void PopulateMinuteDropdown()
        {
            if (minuteDropdown == null) return;
            minuteDropdown.ClearOptions();
            var opts = new List<string>();
            for (int m = 0; m < 60; m++) opts.Add(m.ToString("D2"));
            minuteDropdown.AddOptions(opts);
        }

        private void OnUse24HourModeChanged(bool is24)
        {
            // rebuild hour options when mode toggles
            PopulateHourDropdown();
            amPmDropdown.gameObject.SetActive(!is24);
            SyncTimeControlsToSelected();
        }

        /// <summary>
        /// Show the picker with initial date/time and optional bounds (local kind follows system unless specified).
        /// </summary>
        public void Show(DateTime initialDateTime, DateTime? minDate = null, DateTime? maxDate = null)
        {
            EnsureInitialized();

            selectedDateTime = initialDateTime;
            if (minDate.HasValue) minSelectableDate = minDate.Value;
            if (maxDate.HasValue) maxSelectableDate = maxDate.Value;

            displayedMonth = new DateTime(selectedDateTime.Year, selectedDateTime.Month, 1);
            gameObject.SetActive(true);

            RebuildCalendar();
            PopulateHourDropdownIfNeeded();
            PopulateMinuteDropdownIfNeeded();
            SyncTimeControlsToSelected();
        }

        /// <summary>
        /// Show the picker with initial date/time and optional bounds (local kind follows system unless specified).
        /// </summary>
        public void Show(DateTime initialDateTime, Action<DateTime> onDateTimeSelected, Action onCancelled, DateTime? minDate = null, DateTime? maxDate = null)
        {
            EnsureInitialized();

            OnDateTimeSelected = onDateTimeSelected;
            OnCancelled = onCancelled;

            selectedDateTime = initialDateTime;
            if (minDate.HasValue) minSelectableDate = minDate.Value;
            if (maxDate.HasValue) maxSelectableDate = maxDate.Value;

            displayedMonth = new DateTime(selectedDateTime.Year, selectedDateTime.Month, 1);
            gameObject.SetActive(true);

            RebuildCalendar();
            PopulateHourDropdownIfNeeded();
            PopulateMinuteDropdownIfNeeded();
            SyncTimeControlsToSelected();
        }


        private void PopulateHourDropdownIfNeeded()
        {
            if (hourDropdown != null && hourDropdown.options.Count == 0)
                PopulateHourDropdown();
        }

        private void PopulateMinuteDropdownIfNeeded()
        {
            if (minuteDropdown != null && minuteDropdown.options.Count == 0)
                PopulateMinuteDropdown();
        }

        public void Hide()
        {
            if (hideOnClose) gameObject.SetActive(false);
        }

        // ---------- Calendar logic ----------
        private void RebuildCalendar()
        {
            if (daysGridContainer == null || dayButtonPrefab == null)
            {
                Debug.LogWarning("DateTimePicker: assign daysGridContainer and dayButtonPrefab.");
                return;
            }

            // update header
            if (monthYearLabel != null)
                monthYearLabel.text = displayedMonth.ToString("MMMM yyyy");

            // clear existing
            foreach (var db in activeDayButtons)
            {
                if (db != null)
                {
                    db.OnClicked -= OnDayButtonClicked;
                    Destroy(db.gameObject);
                }
            }
            activeDayButtons.Clear();

            // compute first visible cell
            DateTime firstOfMonth = new DateTime(displayedMonth.Year, displayedMonth.Month, 1);
            int firstDayIndex = ((int)firstOfMonth.DayOfWeek - (int)firstDayOfWeek + 7) % 7;
            int daysInMonth = DateTime.DaysInMonth(displayedMonth.Year, displayedMonth.Month);

            // We will show 6 rows x 7 columns = 42 cells (standard)
            int totalCells = Math.Max(42, daysGridColumns * 6);
            DateTime firstCellDate = firstOfMonth.AddDays(-firstDayIndex);

            for (int i = 0; i < totalCells; i++)
            {
                DateTime cellDate = firstCellDate.AddDays(i);
                var itemGO = Instantiate(dayButtonPrefab, daysGridContainer);
                itemGO.SetActive(true);
                var dateButton = itemGO.GetComponent<DateButton>();
                if (dateButton == null)
                {
                    Debug.LogError("Day button prefab must have DateButton component.");
                    Destroy(itemGO);
                    continue;
                }

                bool isOtherMonth = cellDate.Month != displayedMonth.Month;
                bool selectable = IsDateSelectable(cellDate) && !isOtherMonth; // optional: don't allow selecting other-month days
                bool isSelected = cellDate.Date == selectedDateTime.Date;

                dateButton.Setup(cellDate,
                    selectable,
                    isSelected,
                    isOtherMonth,
                    overrideText: isOtherMonth ? cellDate.Day.ToString() : null);

                dateButton.OnClicked += OnDayButtonClicked;
                activeDayButtons.Add(dateButton);
            }
        }

        private bool IsDateSelectable(DateTime date)
        {
            var d = date.Date;
            if (d < minSelectableDate.Date) return false;
            if (d > maxSelectableDate.Date) return false;
            return true;
        }

        private void OnDayButtonClicked(DateTime clickedDate)
        {
            if (!IsDateSelectable(clickedDate)) return;

            // if clicked date belongs to other month, navigate there
            if (clickedDate.Month != displayedMonth.Month)
            {
                displayedMonth = new DateTime(clickedDate.Year, clickedDate.Month, 1);
                selectedDateTime = new DateTime(clickedDate.Year,
                    clickedDate.Month,
                    clickedDate.Day,
                    selectedDateTime.Hour,
                    selectedDateTime.Minute,
                    0);
                RebuildCalendar();
                return;
            }

            selectedDateTime = new DateTime(clickedDate.Year,
                clickedDate.Month,
                clickedDate.Day,
                selectedDateTime.Hour,
                selectedDateTime.Minute,
                0);

            // rebuild to refresh selection highlight
            RebuildCalendar();
        }

        // ---------- navigation ----------
        private void OnPrevMonthClicked()
        {
            displayedMonth = displayedMonth.AddMonths(-1);
            RebuildCalendar();
        }

        private void OnNextMonthClicked()
        {
            displayedMonth = displayedMonth.AddMonths(1);
            RebuildCalendar();
        }

        // ---------- time UI sync ----------
        private void SyncTimeControlsToSelected()
        {
            if (hourDropdown == null || minuteDropdown == null || use24HourToggle == null) return;

            if (use24HourToggle.isOn)
            {
                // ensure hour dropdown has 0-23
                PopulateHourDropdown();
                hourDropdown.value = Mathf.Clamp(selectedDateTime.Hour, 0, 23);
            }
            else
            {
                // 12-hour mode: show 1-12
                PopulateHourDropdown();
                int hour12 = selectedDateTime.Hour % 12;
                if (hour12 == 0) hour12 = 12;
                hourDropdown.value = Mathf.Clamp(hour12 - 1, 0, 11); // dropdown index 0..11 -> hours 1..12

                if (amPmDropdown != null)
                    amPmDropdown.value = selectedDateTime.Hour >= 12 ? 1 : 0;
            }

            minuteDropdown.value = Mathf.Clamp(selectedDateTime.Minute, 0, 59);
        }

        private int GetSelectedHourFromControls()
        {
            if (hourDropdown == null || use24HourToggle == null) return selectedDateTime.Hour;

            if (use24HourToggle.isOn)
            {
                // hourDropdown options are 0..23
                return Mathf.Clamp(hourDropdown.value, 0, 23);
            }
            else
            {
                // 12-hour: dropdown indices 0..11 represent 1..12
                int hour12 = Mathf.Clamp(hourDropdown.value + 1, 1, 12);
                bool isPm = amPmDropdown != null && amPmDropdown.value == 1;
                int hour = hour12 % 12;
                if (isPm) hour += 12;
                return hour;
            }
        }

        private int GetSelectedMinuteFromControls()
        {
            if (minuteDropdown == null) return selectedDateTime.Minute;
            return Mathf.Clamp(minuteDropdown.value, 0, 59);
        }

        // ---------- confirm / cancel ----------
        private void OnConfirmClicked()
        {
            int hour = GetSelectedHourFromControls();
            int minute = GetSelectedMinuteFromControls();

            var final = new DateTime(
                selectedDateTime.Year,
                selectedDateTime.Month,
                selectedDateTime.Day,
                hour,
                minute,
                0,
                outputDateTimeKind);

            OnDateTimeSelected?.Invoke(final);
            Hide();
        }

        private void OnCancelClicked()
        {
            OnCancelled?.Invoke();
            Hide();
        }
    }
}

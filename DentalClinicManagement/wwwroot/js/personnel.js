
const positionSelect = document.getElementById("Position");
const dentistSchedule = document.getElementById("dentistSchedule");

const dutyDaysSelect = document.getElementById("DutyDaysSelect");
const dutyDaysInput = document.getElementById("DutyDays");

function toggleDentistSchedule() {
    if (positionSelect.value === "Dentist") {
        dentistSchedule.style.display = "block";
    } else {
        dentistSchedule.style.display = "none";
    }
}

function toggleDutyDays() {
    const savedDays = dutyDaysInput.value;

    if (dutyDaysSelect.value === "Other") {
        dutyDaysInput.style.display = "block";
    } else {
        dutyDaysInput.style.display = "none";
        dutyDaysInput.value = dutyDaysSelect.value;
    }
}

// Handle Position changes
positionSelect.addEventListener("change", toggleDentistSchedule);

// Handle Duty Days changes
dutyDaysSelect.addEventListener("change", function () {
    if (this.value === "Other") {
        dutyDaysInput.value = "";
        dutyDaysInput.style.display = "block";
    } else {
        dutyDaysInput.value = this.value;
        dutyDaysInput.style.display = "none";
    }
});

// Initialize the page
toggleDentistSchedule();

// Detect existing schedule when editing
if (dutyDaysInput.value) {
    if (dutyDaysInput.value === "Monday, Wednesday, Friday" ||
        dutyDaysInput.value === "Tuesday, Thursday, Saturday") {

        dutyDaysSelect.value = dutyDaysInput.value;
        dutyDaysInput.style.display = "none";
    } else {
        dutyDaysSelect.value = "Other";
        dutyDaysInput.style.display = "block";
    }
} else {
    dutyDaysInput.style.display = "none";
}

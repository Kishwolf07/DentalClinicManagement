
document.addEventListener("DOMContentLoaded", function () {

    // Get the appointment date input and dentist dropdown
    const dateInput = document.getElementById("AppointmentDateTime");
    const dentistSelect = document.getElementById("DentistId");

    function setMinimumDateTime() {
        const now = new Date();

        // Format the current local date and time
        const year = now.getFullYear();
        const month = String(now.getMonth() + 1).padStart(2, "0");
        const day = String(now.getDate()).padStart(2, "0");
        const hours = String(now.getHours()).padStart(2, "0");
        const minutes = String(now.getMinutes()).padStart(2, "0");

        // Apply the minimum date and time to the input
        dateInput.min = `${year}-${month}-${day}T${hours}:${minutes}`;
    }

    setMinimumDateTime();

    // Refresh the minimum when the user focuses on the date input
    dateInput.addEventListener("focus", setMinimumDateTime);

    dateInput.addEventListener("change", function () {
        const selectedDate = this.value;

        // Prevent selecting a past appointment date and time
        if (selectedDate < dateInput.min) {
            dateInput.setCustomValidity("Appointment date and time cannot be in the past.");
            dateInput.reportValidity();
            dateInput.value = "";
            dentistSelect.innerHTML =
                '<option value="">-- Select Dentist --</option>';
            return;
        }

        dateInput.setCustomValidity("");

        dentistSelect.innerHTML =
            '<option value="">-- Select Dentist --</option>';

        if (!selectedDate) {
            return;
        }

        // Extract the date without the time
        const appointmentDate = selectedDate.split("T")[0];

        // Request dentists available on the selected day
        fetch('/Appointments/GetDentistsByDay?appointmentDate='
            + encodeURIComponent(appointmentDate))
            .then(response => response.json())
            .then(dentists => {

                if (dentists.length === 0) {
                    dentistSelect.innerHTML =
                        '<option value="">-- No dentists available for this day --</option>';
                    return;
                }

                // Add available dentists to the dropdown
                dentists.forEach(dentist => {
                    const option = document.createElement("option");
                    option.value = dentist.id;
                    option.textContent = dentist.name;

                    dentistSelect.appendChild(option);
                });
            })
            .catch(error => {
                console.error("Error loading dentists:", error);
            });
    });
});

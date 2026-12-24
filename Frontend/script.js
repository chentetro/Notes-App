const saveButton = document.getElementById('btnSave');
const titleInput = document.getElementById('title');
const descriptionInput = document.getElementById('description');
const notesContainer = document.getElementById('notes__container'); 
const deleteButton = document.getElementById('btnDelete');
let selectedNoteId = null;



async function getNoteById(id) {
    try {
        const response = await fetch(`http://localhost:5044/api/Notes/${id}`);

        if (!response.ok) {
            throw new Error(`Server error: ${response.status}`);
        }

        const note = await response.json();
        titleInput.value = note.title;
        descriptionInput.value = note.description;
    } catch (error) {
        console.error("Failed to get note:", error.message);
    }
}
async function addNote(title, description) {
  const body = { title, description };

  try {
    const response = await fetch('http://localhost:5044/api/Notes', {
      method: 'POST',
      body: JSON.stringify(body),
      headers: { "Content-Type": "application/json" }
    });

    if (!response.ok) {
      throw new Error(`Server error: ${response.status}`);
    }

    const data = await response.json();
    console.log("Note created:", data);

    // רענון הרשימה וניקוי הטופס
    titleInput.value = '';
    descriptionInput.value = '';
    getAllNotes();
  } catch (error) {
    console.error("Failed to add note:", error.message);
  }
}

async function updateNote(id, title, description) {
  try {
    const response = await fetch(`http://localhost:5044/api/Notes/${id}`, {
      method: 'PUT',
      body: JSON.stringify({ title, description }),
      headers: { "Content-Type": "application/json" }
    });

    if (!response.ok) {
      throw new Error(`Server error: ${response.status}`);
    }

    titleInput.value = '';
    descriptionInput.value = '';
    selectedNoteId = null;
    getAllNotes();
  } catch (error) {
    console.error("Failed to update note:", error.message);
  }
}

function populateForm(id) {
  selectedNoteId = id;
  getNoteById(id);
}

async function getAllNotes() {
  try {
    const response = await fetch('http://localhost:5044/api/Notes');

    if (!response.ok) {
      throw new Error(`Server error: ${response.status}`);
    }

    const notes = await response.json();
    displayNotes(notes);
  } catch (error) {
    console.error("Failed to get notes:", error.message);
  }
}

function displayNotes(notes) {
  if (!notesContainer) return;
  notesContainer.innerHTML = ''; // מונע שכפול פתקים ברענון

  notes.forEach(note => {
    const noteElement = document.createElement('div');
    noteElement.dataset.id = note.id;
    noteElement.classList.add('note');

    const title = document.createElement('h3');
    title.textContent = note.title;

    const description = document.createElement('p');
    description.textContent = note.description;

    noteElement.append(title, description);
    notesContainer.appendChild(noteElement);
  });

  document.querySelectorAll('.note').forEach(note => {
    note.addEventListener('click', function () {
      populateForm(this.dataset.id);
      deleteButton.style.display = 'inline-block'; // הצגת כפתור מחיקה
    });
  });
}

getAllNotes();

saveButton.addEventListener('click', function () {
  if (selectedNoteId) {
    updateNote(selectedNoteId, titleInput.value, descriptionInput.value);
  } else {
    addNote(titleInput.value, descriptionInput.value);
  }
});

deleteButton.addEventListener('click', function () {
    if (selectedNoteId) {
        deleteNote(selectedNoteId);
        selectedNoteId = null;
        titleInput.value = '';
        descriptionInput.value = '';
        deleteButton.style.display = 'none'; // הסתרת כפתור מחיקה לאחר מחיקה
    }
});

async function deleteNote(id) {
    try {
        const response = await fetch(`http://localhost:5044/api/Notes/${id}`, {
            method: 'DELETE'
        });

        if (!response.ok) {
            throw new Error(`Server error: ${response.status}`);
        }
        getAllNotes();
    } catch (error) {
        console.error("Failed to delete note:", error.message);
    }
}


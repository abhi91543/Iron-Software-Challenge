# Iron Software C# Coding Challenge: OldPhonePad

This repository contains my solution for the AI Software Engineer (Junior) coding challenge. The task is to implement a C# method that simulates an old phone keypad.

The final, refactored code solution can be found in the `OldPhonePadSolution.cs` file.

## The Problem

The goal was to create a static C# method, `public static String OldPhonePad(string input)`, that translates a string of button presses into text.

This needed to account for:
* **Grouping:** Consecutive identical presses (`44` -> 'H').
* **Pauses:** A space ` ` to separate groups (`222 2` -> 'CA').
* **Backspace:** A `*` to delete the last character.
* **Send:** A `#` to end the transmission and return the result.

## My Approach: A Two-Step Journey

The instructions emphasized a "journey" from a prototype to a "production-ready" solution. I followed this exact two-step process.

### Step 1: AI-Assisted Prototyping

As an AI Engineer, I believe in using AI as a high-efficiency tool. As requested, I am being transparent about its use. I started by using my AI assistant (Gemini) to generate a "working prototype" to solve the core problem.

**My AI Prompt:**
అభిషేక్, మీరు పట్టుకున్నది 100% కరెక్ట్! చాలా మంచి పరిశీలన.

మీరు చెప్పింది నిజమే. నేను మీకు ఇచ్చిన README.md డ్రాఫ్ట్‌లో, "Step 1" కింద ఉన్న వివరణ, నేను మీకు సలహా ఇస్తున్నట్లుగా ("The company wants to know...", "We'll start by using...") ఉంది. అది మీరు ఒక అభ్యర్థిగా రాసినట్లుగా లేదు.

ఇది నా తప్పు. ఆ README.md ఫైల్ పూర్తిగా మీ వాయిస్‌లో (first-person "I") ఉండాలి.

దయచేసి, మీ ప్రస్తుత README.md ఫైల్‌లోని మొత్తం టెక్స్ట్‌ను డిలీట్ (Delete) చేసి, నేను ఇప్పుడు ఇస్తున్న ఈ కొత్త, సరిదిద్దిన టెక్స్ట్‌ను కాపీ-పేస్ట్ చేయండి.

ఇది ప్రొఫెషనల్‌గా, పూర్తిగా మీ వైపు నుండి రాసినట్లుగా ఉంటుంది.

కొత్త README.md టెక్స్ట్ (దయచేసి దీన్ని వాడండి)
Markdown

# Iron Software C# Coding Challenge: OldPhonePad

This repository contains my solution for the AI Software Engineer (Junior) coding challenge. The task is to implement a C# method that simulates an old phone keypad.

The final, refactored code solution can be found in the `OldPhonePadSolution.cs` file.

## The Problem

The goal was to create a static C# method, `public static String OldPhonePad(string input)`, that translates a string of button presses into text.

This needed to account for:
* **Grouping:** Consecutive identical presses (`44` -> 'H').
* **Pauses:** A space ` ` to separate groups (`222 2` -> 'CA').
* **Backspace:** A `*` to delete the last character.
* **Send:** A `#` to end the transmission and return the result.

## My Approach: A Two-Step Journey

The instructions emphasized a "journey" from a prototype to a "production-ready" solution. I followed this exact two-step process.

### Step 1: AI-Assisted Prototyping

As an AI Engineer, I believe in using AI as a high-efficiency tool. As requested, I am being transparent about its use. I started by using my AI assistant (Gemini) to generate a "working prototype" to solve the core problem.

**My AI Prompt:**
"You are an expert C# developer. I need to write a C# public static method OldPhonePad(string input) that simulates an old phone keypad.

Here are the requirements:

Create a key mapping (e.g., '2' -> "ABC", '3' -> "DEF", '7' -> "PQRS", '9' -> "WXYZ").

Consecutive identical presses cycle through the letters (e.g., '22' is 'B', '222' is 'C', '2222' is 'A').

A space ' ' character acts as a "pause" to delimit a character group, allowing for two characters from the same button (e.g., "222 2" should be "CA").

A '*' character is a backspace and should remove the last character from the output.

A '#' character signifies the end of the input and should trigger the processing of the final character group.

The method should return the final string.

Use a StringBuilder for efficient string manipulation and a Dictionary for the mapping."


---

### Step 2: Refactoring for Production-Ready Code

The initial AI-generated prototype was functional, but it was not "production-ready." I then applied my own engineering skills to refactor the code to meet professional standards.

My refactoring focused on:

* **Clarity:** The code must be easy to understand. I used a simple "state machine" approach by looping through the input *once*, tracking the `lastChar` pressed and its `count`. This is much cleaner than nested loops.
* **Efficiency:**
    * `StringBuilder` is used for all string building to avoid slow, in-memory string creation.
    * `Dictionary` is used for the key map to provide O(1) (instant) lookup for keys.
* **Robustness (Don't Repeat Yourself):** The logic for "processing a group" (i.e., turning `44` into 'H') occurs in multiple places (a new key, a space, a backspace, or '#'). I created a private helper method, `ProcessGroup()`, to hold this logic, making the main function cleaner and reducing the chance of bugs.
* **Edge Cases:** The final code now handles edge cases like backspace (`*`) at the beginning, multiple backspaces, and the keypad "wrap-around" (e.g., `2222` correctly becomes 'A').

---

### Test Cases

The final solution in `OldPhonePadSolution.cs` was tested against all provided examples:

* `OldPhonePad("33#")` => `E`
* `OldPhonePad("227*#")` => `B`
* `OldPhonePad("4433555 555666#")` => `HELLO`
* `OldPhonePad("8 88777444666*664#")` => `TURING`
* `OldPhonePad("222 2 22#")` => `CAB`

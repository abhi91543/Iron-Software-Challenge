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

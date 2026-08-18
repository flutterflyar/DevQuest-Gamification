"use strict";

// =============================================================
// DEVQUEST CODING ARENA
// =============================================================

// =============================================================
// GLOBAL VARIABLES
// =============================================================

let arenaEditor = null;

let isRunning = false;

let isSubmitting = false;

// =============================================================
// PAGE LOAD
// =============================================================

document.addEventListener("DOMContentLoaded", function () {

    registerEvents();

    initializeEditor();

    hideRewardPanel();

    clearConsole();

    writeConsole("Waiting for execution...");

});

// =============================================================
// INITIALIZE MONACO
// =============================================================

function initializeEditor() {

    const timer = setInterval(function () {

        if (window.editor) {

            arenaEditor = window.editor;

            clearInterval(timer);

            console.log("DevQuest Monaco Ready");

        }

    }, 100);

}

// =============================================================
// REGISTER EVENTS
// =============================================================

function registerEvents() {

    const runButton =
        document.getElementById("btnRun");

    const submitButton =
        document.getElementById("btnSubmit");

    const resetButton =
        document.getElementById("btnReset");

    if (runButton)
        runButton.addEventListener(
            "click",
            runCode);

    if (submitButton)
        submitButton.addEventListener(
            "click",
            submitCode);

    if (resetButton)
        resetButton.addEventListener(
            "click",
            resetCode);

}

// =============================================================
// RESET EDITOR
// =============================================================

function resetCode() {

    if (!arenaEditor)
        return;

    arenaEditor.setValue(

        document
            .getElementById("starterCode")
            .value

    );

    hideRewardPanel();

    clearConsole();

    writeConsole(

        "Starter code restored."

    );

}

// =============================================================
// CONSOLE
// =============================================================

function clearConsole() {

    document
        .getElementById("consoleOutput")
        .innerText = "";

}

function writeConsole(text) {

    document
        .getElementById("consoleOutput")
        .innerText = text;

}

function appendConsole(text) {

    document
        .getElementById("consoleOutput")
        .innerText +=

        "\n" + text;

}

// =============================================================
// BUTTON LOADING
// =============================================================

function setButtonLoading(

    buttonId,

    loading,

    loadingText

) {

    const button =
        document.getElementById(
            buttonId);

    if (!button)
        return;

    if (loading) {

        button.disabled = true;

        button.dataset.originalText =
            button.innerHTML;

        button.innerHTML =

            `<span class="spinner-border spinner-border-sm me-2"></span>${loadingText}`;

    }
    else {

        button.disabled = false;

        button.innerHTML =
            button.dataset.originalText;

    }

}

// =============================================================
// REWARD PANEL
// =============================================================

function hideRewardPanel() {

    const panel =
        document.getElementById(
            "rewardPanel");

    if (panel)
        panel.style.display =
            "none";

}

function showRewardPanel(

    xp,

    coins

) {

    document
        .getElementById(
            "rewardXP")
        .innerText = xp;

    document
        .getElementById(
            "rewardCoins")
        .innerText = coins;

    document
        .getElementById(
            "rewardPanel")
        .style.display =
        "block";

}

// =============================================================
// UPDATE PLAYER STATS
// =============================================================

function updatePlayer(result) {

    const xp =
        document.getElementById(
            "currentXP");

    const level =
        document.getElementById(
            "currentLevel");

    const coins =
        document.getElementById(
            "currentCoins");

    if (xp)
        xp.innerText =
            result.currentXP;

    if (level)
        level.innerText =
            result.currentLevel;

    if (coins)
        coins.innerText =
            result.currentCoins;

}

// =============================================================
// RUN CODE
// =============================================================

// =============================================================
// RUN CODE
// =============================================================

async function runCode() {

    if (isRunning)
        return;

    if (!arenaEditor) {

        writeConsole("Editor is still loading...");

        return;

    }

    isRunning = true;

    setButtonLoading(
        "btnRun",
        true,
        "Running...");

    clearConsole();

    writeConsole("Compiling...\n");

    try {

        const response =
            await fetch(
                "/CodingArena/Run",
                {
                    method: "POST",

                    headers: {
                        "Content-Type": "application/json"
                    },

                    body: JSON.stringify({

                        sourceCode:
                            arenaEditor.getValue(),

                        language:
                            document
                                .getElementById("language")
                                .value

                    })

                });

        const result =
            await response.json();

        displayRunResult(result);

    }
    catch (error) {

        console.error(error);

        writeConsole(

            "Unexpected Error\n\n"

            + error.message);

    }
    finally {

        isRunning = false;

        setButtonLoading(
            "btnRun",
            false);

    }

}

// =============================================================
// DISPLAY RUN RESULT
// =============================================================

function displayRunResult(result) {

    clearConsole();

    if (!result.success) {

        writeConsole(

            result.error ??

            "Compilation failed.");

        return;

    }

    let output = "";

    output +=
        "=====================================\n";

    output +=
        " DEVQUEST EXECUTION RESULT\n";

    output +=
        "=====================================\n\n";

    output +=
        "OUTPUT\n";

    output +=
        "------\n";

    output +=
        (result.output || "(No Output)");

    output +=
        "\n\n";

    output +=
        "Compilation : " +

        (result.compilationSucceeded

            ? "SUCCESS"

            : "FAILED");

    output +=
        "\n";

    output +=
        "Runtime     : " +

        (result.runtimeSucceeded

            ? "SUCCESS"

            : "FAILED");

    output +=
        "\n";

    output +=
        "Execution   : " +

        result.executionTimeMs +

        " ms";

    output +=
        "\n";

    output +=
        "Memory      : " +

        result.memoryUsageMB +

        " MB";

    if (result.totalTests > 0) {

        output +=
            "\n\n";

        output +=
            "TEST CASES\n";

        output +=
            "----------\n";

        output +=
            "Passed : " +

            result.passedTests +

            "/" +

            result.totalTests;

        output +=
            "\n";

        output +=
            "Failed : " +

            result.failedTests;

    }

    writeConsole(output);

}
// =============================================================
// SUBMIT CODE
// =============================================================

async function submitCode() {

    if (isSubmitting)
        return;

    if (!arenaEditor) {

        writeConsole(
            "Editor is still loading...");

        return;

    }

    isSubmitting = true;

    setButtonLoading(
        "btnSubmit",
        true,
        "Submitting...");

    clearConsole();

    writeConsole(
        "Submitting solution...\n");

    try {

        const response =
            await fetch(
                "/CodingArena/Submit",
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json"
                    },

                    body: JSON.stringify({

                        challengeId:
                            document
                                .getElementById("challengeId")
                                .value,

                        language:
                            document
                                .getElementById("language")
                                .value,

                        sourceCode:
                            arenaEditor.getValue()

                    })

                });

        const result =
            await response.json();

        displaySubmissionResult(
            result);

    }
    catch (error) {

        console.error(error);

        writeConsole(

            "Unexpected Error\n\n"

            + error.message);

    }
    finally {

        isSubmitting = false;

        setButtonLoading(
            "btnSubmit",
            false);

    }

}

// =============================================================
// DISPLAY SUBMISSION RESULT
// =============================================================

function displaySubmissionResult(result) {

    clearConsole();

    //--------------------------------------------------------
    // REQUEST FAILED
    //--------------------------------------------------------

    if (!result.success) {

        writeConsole(

            result.error ??

            result.message ??

            "Submission failed.");

        return;

    }

    let text = "";

    text +=
        "=====================================\n";

    text +=
        " SUBMISSION RESULT\n";

    text +=
        "=====================================\n\n";

    text +=
        "Compilation : " +

        (result.compilationSucceeded

            ? "SUCCESS"

            : "FAILED");

    text +=
        "\n";

    text +=
        "Runtime     : " +

        (result.runtimeSucceeded

            ? "SUCCESS"

            : "FAILED");

    text +=
        "\n";

    text +=
        "Tests Passed : " +

        result.passedTests +

        "/" +

        result.totalTests;

    text +=
        "\n";

    text +=
        "Execution    : " +

        result.executionTimeMs +

        " ms";

    text +=
        "\n";

    text +=
        "Memory       : " +

        result.memoryUsageMB +

        " MB";

    text +=
        "\n\n";

    text +=
        "OUTPUT\n";

    text +=
        "------\n";

    text +=
        (result.output || "(No Output)");

    writeConsole(text);

    //--------------------------------------------------------
    // NOT SOLVED
    //--------------------------------------------------------

    if (!result.challengeCompleted)
        return;

    //--------------------------------------------------------
    // REWARD PANEL
    //--------------------------------------------------------

    showRewardPanel(

        result.xpEarned,

        result.coinsEarned);

    //--------------------------------------------------------
    // UPDATE PLAYER
    //--------------------------------------------------------

    updatePlayer(result);

    //--------------------------------------------------------
    // NEXT CHALLENGE
    //--------------------------------------------------------

    if (result.hasNextChallenge) {
        const message =
            "🎉 Challenge Completed!\n\n" +

            "Reward\n" +

            "XP: +" + result.xpEarned + "\n" +

            "Coins: +" + result.coinsEarned + "\n\n" +

            "Next Challenge\n" +

            result.nextChallengeTitle +

            "\n\n" +

            "Open the next challenge now?";

        const openNext =
            confirm(message);

        if (openNext) {
            window.location =
                "/CodingArena/Index?challengeId=" +
                result.nextChallengeId;
        }

        return;
    }

    //--------------------------------------------------------
    // ALL CHALLENGES COMPLETED
    //--------------------------------------------------------

    if (result.allChallengesCompleted) {

        alert(

            "Congratulations!\n\n" +

            "You completed every challenge in DevQuest.");

    }

}
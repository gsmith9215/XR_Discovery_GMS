using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace XRDiscovery.Vocabulary
{
    internal enum TestPromptMode { Words, Audio, Both }

    internal sealed class VocabularyTestController
    {
        private readonly VocabularyApp app;
        private readonly TestScreen screen;
        private Coroutine feedback;
        private bool answering;
        private string name;
        private System.Action back;
        public TestSession Session { get; private set; }

        public VocabularyTestController(VocabularyApp app)
        {
            this.app = app;
            screen = new TestScreen(app.View, app.Screens);
        }

        private void LoadAudio() =>
            app.AudioPlayer.Load(Session.CurrentQuestion.TargetId, app.JapaneseMaleVoice, app.GameVoiceSpeedPercent);

        private void PlayAudio()
        {
            if (app.Screen == VocabularyScreen.Test && !answering) app.AudioPlayer.Replay();
        }

        private void PlayPromptAudio()
        {
            if (app.GamePromptMode != TestPromptMode.Words) PlayAudio();
        }

        private void RefreshPrompt()
        {
            var target = app.Library.Get(Session.CurrentQuestion.TargetId);
            screen.UpdatePrompt(app.Prompt(target), app.GamePromptMode, app.JapaneseMaleVoice,
                app.GameVoiceSpeedPercent, app.AudioPlayer.HasRecording);
        }

        private void ToggleMode()
        {
            app.GamePromptMode = (TestPromptMode)(((int)app.GamePromptMode + 1) % 3);
            app.AudioPlayer.Stop();
            RefreshPrompt();
            PlayPromptAudio();
        }

        private void ToggleVoice()
        {
            app.JapaneseMaleVoice = !app.JapaneseMaleVoice;
            LoadAudio();
            RefreshPrompt();
            PlayPromptAudio();
        }

        private void ToggleSpeed()
        {
            app.GameVoiceSpeedPercent = VocabularyAudioPlayer.NextSpeed(app.GameVoiceSpeedPercent);
            LoadAudio();
            RefreshPrompt();
            PlayPromptAudio();
        }

        public void Start(string setName, IEnumerable<string> ids, System.Action returnToPreview = null)
        {
            var valid = app.ValidIds(ids);
            if (valid.Length == 0) return;
            Suspend();
            name = setName;
            back = returnToPreview ?? app.ShowMainMenu;
            Session = new TestSession(valid, app.Library.AllItemIds, new System.Random(), id => app.Prompt(app.Library.Get(id)));
            app.Presenter.Recenter(app.View.PlacementOrigin, app.View.PlacementForward);
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            if (Session.IsRoundComplete) { ShowResults(); return; }
            app.NewPage(VocabularyScreen.Test, false);
            var question = Session.CurrentQuestion;
            app.Presenter.ShowItems(question.ChoiceIds.Select(app.Library.Get).ToArray(), true);
            LoadAudio();
            screen.Question(name, Session, app.Prompt(app.Library.Get(question.TargetId)), app.GamePromptMode,
                app.JapaneseMaleVoice, app.GameVoiceSpeedPercent, app.AudioPlayer.HasRecording,
                () => app.Confirm("Leave this test?", "This round's progress will be discarded. Your custom sets are already saved.", Leave, ShowQuestion),
                app.Recenter, ToggleMode, ToggleVoice, ToggleSpeed, PlayAudio);
            PlayPromptAudio();
        }

        public void Answer(string id)
        {
            if (app.Screen != VocabularyScreen.Test || answering || Session == null || Session.IsRoundComplete) return;
            answering = true;
            app.AudioPlayer.Stop();
            app.Presenter.StopAcceptingHits();
            var question = Session.CurrentQuestion;
            var target = app.Library.Get(question.TargetId);
            bool correct = Session.SubmitAnswer(question.Sequence, id);
            app.Presenter.ShowAnswerFeedback(id, correct);
            screen.Feedback(correct, target);
            feedback = app.StartCoroutine(AdvanceAfterFeedback(correct));
        }

        private IEnumerator AdvanceAfterFeedback(bool correct)
        {
            yield return new WaitForSecondsRealtime(VocabularyFeedbackTiming.AnswerSeconds(correct));
            feedback = null;
            ShowQuestion();
        }

        private void ShowResults()
        {
            app.NewPage(VocabularyScreen.Results);
            screen.Results(Session, Session.MissedItemIds.Select(app.Library.Get).ToArray(), PlayResultAudio,
                NextMissedRound, Retest, app.ShowMainMenu, Leave);
        }

        private void Leave()
        {
            Reset();
            back();
        }

        private void PlayResultAudio(string id)
        {
            if (app.Screen != VocabularyScreen.Results || app.Library.Get(id) == null) return;
            app.AudioPlayer.Load(id, app.JapaneseMaleVoice, 75);
            app.AudioPlayer.Replay();
        }

        public void NextMissedRound()
        {
            if (app.Screen == VocabularyScreen.Results && Session.StartNextMissedRound()) ShowQuestion();
        }

        public void Retest()
        {
            if (Session == null) return;
            Suspend();
            Session.Retest();
            ShowQuestion();
        }

        public void Suspend()
        {
            if (feedback != null) { app.StopCoroutine(feedback); feedback = null; }
            answering = false;
            app.Presenter.StopAcceptingHits();
        }

        public void Reset() { Suspend(); Session = null; }
    }
}

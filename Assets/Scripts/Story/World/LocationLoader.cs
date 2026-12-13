using KK.Story.Dialogue;
using System.Collections;
using KK.Story.Player;
using KK.Story.Progress;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

namespace KK.Story.World
{
    public sealed class LocationLoader : MonoBehaviour
    {
        [SerializeField] private Location[] _locations;
        [SerializeField] private Location _current;
        [SerializeField] private PlayerMovement _player;
        [SerializeField] private CinemachineConfiner2D _confiner;
        [SerializeField] private CanvasGroup _curtain;
        [SerializeField, Min(0)] private float _fadeSeconds = .2f;
        private bool _travelling;
        [SerializeField] private TMP_Text _objective;
        public StoryProgress Progress { get; private set; }

        public Location Current => _current;
        public bool Travelling => _travelling;
        public string PreviousId { get; private set; }

        public void Initialize(StoryProgress progress)
        {
            Progress = progress;
            var previous = _current;
            previous.gameObject.SetActive(false);
            _current = Instantiate(FindLocation("TownSquare"), previous.transform.parent, false);
            Destroy(previous.gameObject);
        }

        private void Start()
        {
            var start = _current.GetComponent<StoryLocation>();
            Progress ??= new StoryProgress(start ? start.PreviewStep : StoryStep.ReadSign);
            PlacePlayer(_current.FindSpawn("InitialSpawn"));
        }

        private void RefreshStory()
        {
            var story = _current.GetComponent<StoryLocation>();
            var hint = story ? story.Apply(Progress, RefreshStory, GetComponentInChildren<NoteView>()) : null;
            _objective.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(hint));
            _objective.text = hint ?? string.Empty;
        }

        public Location FindLocation(string id)
        {
            foreach (var location in _locations)
                if (location && location.Id == id) return location;
            return null;
        }

        public void Travel(string id, string point)
        {
            if (_travelling || !_player.CanMove || !isActiveAndEnabled) return;
            var destination = FindLocation(id);
            if (!destination || !destination.Bounds || !destination.FindSpawn(point))
            {
                Debug.LogError($"Не найден переход в {id}, точка {point}", this);
                return;
            }
            StartCoroutine(ChangeLocation(destination, point));
        }

        private IEnumerator ChangeLocation(Location destination, string point)
        {
            _travelling = true;
            _player.SetControlEnabled(false);
            yield return FadeTo(1);

            var previous = _current;
            PreviousId = previous.Id;
            previous.gameObject.SetActive(false);
            _current = Instantiate(destination, previous.transform.parent, false);
            PlacePlayer(_current.FindSpawn(point));
            Destroy(previous.gameObject);
            // Камера должна пересчитать границы до открытия экрана.
            yield return null;
            yield return FadeTo(0);
            Finish();
        }

        private void PlacePlayer(Transform spawn)
        {
            RefreshStory();
            var body = _player.GetComponent<Rigidbody2D>();
            body.position = spawn.position;
            _player.transform.position = spawn.position;
            _confiner.BoundingShape2D = _current.Bounds;
            _confiner.InvalidateBoundingShapeCache();
            _confiner.GetComponent<CinemachineCamera>().PreviousStateIsValid = false;
        }

        private IEnumerator FadeTo(float target)
        {
            if (_fadeSeconds <= 0) _curtain.alpha = target;
            while (_curtain.alpha != target)
            {
                _curtain.alpha = Mathf.MoveTowards(_curtain.alpha, target, Time.unscaledDeltaTime / _fadeSeconds);
                yield return null;
            }
        }

        private void OnDisable()
        {
            if (!_travelling) return;
            StopAllCoroutines();
            Finish();
        }

        private void Finish()
        {
            _travelling = false;
            if (_curtain) _curtain.alpha = 0;
            if (_player) _player.SetControlEnabled(true);
        }
    }
}

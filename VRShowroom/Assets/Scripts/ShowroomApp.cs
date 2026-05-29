using UnityEngine;

namespace VRShowroom
{
    /// <summary>
    /// 쇼룸의 단일 진입점. 빈 GameObject 에 이 컴포넌트 하나만 붙이면
    /// 공간 생성(ShowroomBootstrapper), 환경 테마(EnvironmentController),
    /// 안내 UI(ShowroomUIPanel) 를 자동으로 구성·연결한다.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class ShowroomApp : MonoBehaviour
    {
        private void Awake()
        {
            var bootstrapper = GetOrAdd<ShowroomBootstrapper>();
            var environment = GetOrAdd<EnvironmentController>();
            var uiPanel = GetOrAdd<ShowroomUIPanel>();

            uiPanel.environment = environment;
        }

        private T GetOrAdd<T>() where T : Component
        {
            var existing = GetComponent<T>();
            return existing != null ? existing : gameObject.AddComponent<T>();
        }
    }
}

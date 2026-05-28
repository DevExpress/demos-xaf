#nullable enable
namespace FeatureCenter.Blazor.Services {
    public class InitialApplicationState {
    }
    public class InitialApplicationStateProvider {
        public InitialApplicationState Create() {
            InitialApplicationState state = new InitialApplicationState();
            return state;
        }
    }
    public class InitialApplicationStateInitializer {
        public void Initialize(InitialApplicationState state) {
        }
    }
}
#nullable restore

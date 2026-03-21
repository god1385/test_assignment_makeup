using System.Collections.Generic;
using Core.Makeup.Data;
using Core.Makeup.Initializers;
using Core.Makeup.Models;
using Core.Makeup.StateMachine;
using Core.Makeup.Views;
using UnityEngine;
using Zenject;

namespace Core.Makeup.Installers
{
    public class MakeupInstaller : MonoInstaller
    {
        [SerializeField] private List<ToolView> _staticToolViews;
        [SerializeField] private MakeupBookView _makeupBookView;
        [SerializeField] private List<MakeupTabConfig> _tabConfigs;
        [SerializeField] private DragInputView _dragInputView;
        [SerializeField] private FaceZoneView _faceZoneView;
        [SerializeField] private HandView _handView;
        [SerializeField] private CharacterFaceView _characterFaceView;

        public override void InstallBindings()
        {
            Container.Bind<MakeupRuntimeContext>().AsSingle();

            Container.BindInterfacesTo<MakeupInitializer>().AsSingle();
            Container.BindInterfacesTo<MakeupFlowController>().AsSingle();
            Container.BindInterfacesAndSelfTo<MakeupBookController>().AsSingle();

            Container.Bind<IMakeupStateMachine>().To<MakeupStateMachine>().AsSingle();
            Container.Bind<IdleStateController>().AsSingle();
            Container.Bind<PickToolStateController>().AsSingle();
            Container.Bind<DragToFaceStateController>().AsSingle();
            Container.Bind<ApplyToolStateController>().AsSingle();
            Container.Bind<ReturnHandStateController>().AsSingle();
            Container.Bind<ResetMakeupStateController>().AsSingle();

            Container.Bind<List<ToolView>>().FromInstance(_staticToolViews).AsSingle();
            Container.Bind<MakeupBookView>().FromInstance(_makeupBookView).AsSingle();
            Container.Bind<List<MakeupTabConfig>>().FromInstance(_tabConfigs).AsSingle();
            Container.Bind<DragInputView>().FromInstance(_dragInputView).AsSingle();
            Container.Bind<FaceZoneView>().FromInstance(_faceZoneView).AsSingle();
            Container.Bind<HandView>().FromInstance(_handView).AsSingle();
            Container.Bind<CharacterFaceView>().FromInstance(_characterFaceView).AsSingle();
        }
    }
}

using Anthill.Inject;
using StandaloneHumster;
using TopCore.Audio;
using TopCore.IAP;
using TopCore.Store;
using TopCore.UI;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     Данный класс следует запускать первым при инициализации игры.
    ///     Настройку порядка инициализации скриптов можно найти в Player Settings ▶ Scripts Execution Order.
    /// </summary>
    [DefaultExecutionOrder(-9999)]
    public class Game : AntAbstractBootstrapper
    {
        #region Public Variables

        public IInjectContainer injectContainer;

        #endregion Public Variables

        #region Getters / Setters

        public Canvas canvas;
        public Canvas canvasWorld;

        //public Menu menu { get; private set; }
        public LevelManager levelManager { get; private set; }

        #endregion Getters / Setters

        private GameManagerMaster _gameManagerMaster;

        #region AntAbstractBootstrapper Implementation

        /// <summary>
        ///     Данный метод вызывается в Awake базового класса Game, здесь необходимо получить доступ
        ///     ко всем менеджерам и зарегистрировать их в DiContainer чтобы можно было получать к ним
        ///     доступ в любом другом месте.
        /// </summary>
        public override void Configure(IInjectContainer aContainer)
        {
            injectContainer = aContainer;

            aContainer.RegisterSingleton(this);

            aContainer.RegisterSingleton(canvas);

            // Менеджер уровней.
            levelManager = GetComponent<LevelManager>();
            aContainer.RegisterSingleton(levelManager);

            _gameManagerMaster = FindObjectOfType<GameManagerMaster>();
            aContainer.RegisterSingleton(_gameManagerMaster);

            aContainer.RegisterSingleton(FindObjectOfType<AsyncPooler>());
            aContainer.RegisterSingleton(FindObjectOfType<SoundManager>());
            aContainer.RegisterSingleton(FindObjectOfType<FeedbackController>());
            aContainer.RegisterSingleton(FindObjectOfType<CameraController>());
            aContainer.RegisterSingleton(FindObjectOfType<OfferManager>());
            aContainer.RegisterSingleton(FindObjectOfType<TutorialMaster>());
            aContainer.RegisterSingleton(FindObjectOfType<MineGenerator>());
            aContainer.RegisterSingleton(FindObjectOfType<MissionMaster>());
            aContainer.RegisterSingleton(FindAnyObjectByType<ProgressionMetafarm>());
            aContainer.RegisterSingleton(FindAnyObjectByType<GameIapManager>());
            aContainer.RegisterSingleton(FindAnyObjectByType<NetworkCheckingComponent>());

            // Инициализация контроллеров UI.
            InitializeUI();
        }

        #endregion AntAbstractBootstrapper Implementation

        #region Unity Calls

        /// <summary>
        ///     Точка входа в игру.
        /// </summary>
        private void Start()
        {
#if UNITY_EDITOR
            Application.targetFrameRate = 6000;
#else
            Application.targetFrameRate = 60;
#endif
            QualitySettings.vSyncCount = 0;
            //RemoteConfig.instance.EventConfigUpdate += UpdateConfigHandler;
            Settings.InitializeSettings();
            Menu.InitializeControllers();
            LocWrapper.Init();

            SimplePurchase.Initialize();
            PromoCodeService.CallClientRegistration();
            _gameManagerMaster.CallEventPrepare();
        }

        private void OnDestroy()
        {
            LocWrapper.Destroy();
        }

        #endregion Unity Calls

        #region Private Methods

        /// <summary>
        ///     Инициализация контроллеров для UI.
        /// </summary>
        private void InitializeUI()
        {
            var menu = new Menu();
            menu.Create<TransitionController>();
            menu.Create<InGameController>();
            menu.Create<SettingsController>();
            menu.Create<DialogController>();
            menu.Create<FlyingLabelController>();
            menu.Create<FlyingCoinsController>();
            menu.Create<LobbyController>();
            menu.Create<NavigationController>();
            menu.Create<OfferBoxController>();
            menu.Create<OfferController>();
            menu.Create<StoreController>();
            menu.Create<LockScreenController>();
            menu.Create<BubbleTextController>();
            //Game
            menu.Create<MineController>();
            menu.Create<MetafarmPromoController>();
            menu.Create<MetafarmPrizeController>();
            menu.Create<MetafarmController>();
            menu.Create<CardPreviewController>();
            menu.Create<CardsCollectionController>();
            menu.Create<ChestController>();
            menu.Create<HamsterController>();
            menu.Create<PromoCodesController>();
            menu.Create<GeneratorPreviewController>();
            menu.Create<BoostController>();
            menu.Create<BoostNotificationController>();
            menu.Create<TutorialController>();
            menu.Create<NoInternetConnectionController>();
        }

        #endregion Private Methods

        #region Event Handlers

        private void UpdateConfigHandler()
        {
            RemoteConfig.instance.EventConfigUpdate -= UpdateConfigHandler;
            // Конфигурация по умолчанию.
            int[] config = { 85 }; // включена задержка/время в секундах

            // Считываем значения с сервера.
            RemoteConfig.GetConfigAsInt(ConfigId.AdTimer, '/', ref config);
            //AdWrapper.IsUseDelayBetweenInterstitials = true;//config[0] >= 1;
            AdWrapper.delayBetweenInterstitials = config[0];
            Debug.Log($"UpdateConfigHandler: config.len = {config.Length} config[0] = {config[0]}");

            ADebug.Verbose($"IsUseDelay: {AdWrapper.isUseDelayBetweenInterstitials}, Delay: {AdWrapper.delayBetweenInterstitials} sec.",
                           "[InterstitialSettings]");
        }

        #endregion Event Handlers
    }
}
internal interface IController
{
    void Create();

    void Init();

    void Show(bool instant = false);

    void Hide(bool instant = false);

    void Destroy();
}
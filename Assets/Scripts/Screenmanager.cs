using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    public GameObject bakePage;
    public GameObject ordersPage;
    public GameObject packPage;
    public GameObject recipesPage;
    public GameObject mainPage;

    void Start()
    {
        // Show the Bake page by default when the game starts
        ShowMainPage();
    }

    public void ShowMainPage()
    {
        SetActivePage(mainPage);
    }

    public void ShowBakePage()
    {
        SetActivePage(bakePage);
    }

    public void ShowOrdersPage()
    {
        SetActivePage(ordersPage);
    }

    public void ShowPackPage()
    {
        SetActivePage(packPage);
    }

    public void ShowRecipesPage()
    {
        SetActivePage(recipesPage);
    }

    private void SetActivePage(GameObject pageToShow)
    {
        mainPage.SetActive(pageToShow == mainPage);
        bakePage.SetActive(pageToShow == bakePage);
        ordersPage.SetActive(pageToShow == ordersPage);
        packPage.SetActive(pageToShow == packPage);
        recipesPage.SetActive(pageToShow == recipesPage);
    }
}
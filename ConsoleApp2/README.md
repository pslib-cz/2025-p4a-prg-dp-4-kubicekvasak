Reseni - Navigacni system pro konzolovou aplikaci

Pouzity navrhovy vzor: Composite (Skladba)

Proc jsme zvolili tento pristup:

Menu ma stromovou strukturu - hlavni menu obsahuje polozky, nektere jsou koncove (spusti akci), jine jsou podmenu s dalsimi polozkami. Tato hierarchie muze byt libovolne hluboka.

Composite pattern definuje spolecne rozhrani (PolozkaMenu) pro vsechny objekty ve stromu. Muzeme volat metodu Zobraz() na jakoukoliv polozku bez ohledu na to, jestli je to jednoducha akce nebo slozite podmenu.

Zadani pozaduje, aby kod nemusel zjistovat typy objektu pomoci if nebo switch. Composite to resi polymorfismem - kazda trida ma vlastni implementaci metody Zobraz(). AkcniPolozka vypise pouze sebe, Podmenu vypise sebe a rekurzivne zavola Zobraz() na vsechny sve potomky.

Cele menu lze vypsat jednim volanim hlavniMenu.Zobraz() na korenovou polozku. Rekurze projde celym stromem.

Struktura:
- PolozkaMenu = abstraktni trida (Component)
- AkcniPolozka = koncova polozka, provadi akci (Leaf)
- Podmenu = kontejner s dalsimi polozkami (Composite)

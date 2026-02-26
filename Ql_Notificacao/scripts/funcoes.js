function openPopup(url, h, w, t) {
    if (url != null && h != null && w != null && t != null) {
        debugger;
        urlBase = location.href.substring(0, location.href.lastIndexOf("/") + 1);
        url = urlBase + url;


        //var result = window.showModalDialog(url, "", "status:no");
        //alert(result);

        window.open(url, 'Anexar Arquivos', 'width = ' + h + ', height = ' + w + ', resizable = false, modal = true, left = 80, top = 120');

        //$('#MinhaModal').html('<iframe border=0 width="100%" height ="100%" src="' + url + '"> </iframe>');
        //$("#MinhaModal").dialog({
        //    title: t,
        //    modal: true,
        //    autoOpen: true,
        //    height: h,
        //    width: w,
        //    resizable: false,
        //    position: ['right-10', 'top+30'],
        //    closeOnEscape: false,
        //    dialogClass: "alert"
        //});
    }
}
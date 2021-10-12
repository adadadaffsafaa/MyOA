define(['hbs!js/InstallStatement/InstallStatement'], function (Template) {
    var $ = Dom7;


    function render(params) {
        console.log("__________________________________________");
        console.log("进入已完成维护单页面渲染....");
        console.log("当前登录用户...." + params.UserID);

        //将返回的容器html放在事件中
        $('.InstallStatement').html(Template({ Sameday: params.Sameday, model: params, UserID: params.UserID }));

        bindEvents(params.bindings);
    }

    function bindEvents(bindings) {
        console.log("进入点击view");
        for (var i in bindings) {
            $(bindings[i].element).on(bindings[i].event, bindings[i].handler);
            console.log("安装结单列表的按钮:" + bindings[i].element);
        }
    }

    return {
        render: render
    };
});
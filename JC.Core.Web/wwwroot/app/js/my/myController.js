define(["app", "js/contacts/contactModel", "js/my/myView"], function (app, Contact, View) {

    var contact = null;

    //点击按钮的绑定事件
    var bindings = [{
        element: '.contact-delete-button',
        event: 'click',
        handler: GetUserInfo
    }];

    function init(query) {
console.log("个人中心!!");
        View.render({
            model: contact,
            bindings: bindings,

        });
        GetUserInfo();
    }

    function GetUserInfo() {
        console.log("调用测试接口");
        $$.ajax({
            url: app.postUrl + "/ AppMaintainData/GetMaintainTask",    //请求的url地址
            method: "POST",
            async: true,
            //data:JSON.stringify(data),
            //跨越请求带上cookies
            xhrFields: {
                withCredentials: true
            },
            //设置跨域属性
            crossDomain: true,
            contentType: "application/json",
            success: function (data, textStatus) {
                console.log("我是ajax返回值：" + data)
            }
        });
    }


    return {
        init: init
    };
});
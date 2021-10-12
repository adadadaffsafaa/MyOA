define(["app", "js/TaskAllocationListEdit/TaskAllocationListEditView", "jquery"], function (app, TaskAllocationListEditView, $) {

    //定义点击
    var bindings = [{
        //点击提交按钮（分配）
        element: '.item-link-Edit',
        event: 'click',
        handler: EditMaintain
    },
    ];

    //初始化
    function init(query) {
        console.log("_____________________________任务分配-编辑维护表单____________________________________");
        var hk = localStorage.getItem("HK");//从缓存中取客户名称
        var car = localStorage.getItem("car");//从缓存中取车牌号
        console.log(hk.substring(0, hk.lastIndexOf(',')));
        console.log(car.substring(0, car.lastIndexOf(',')));
        var GetJFperson_ = GetJFperson();
        TaskAllocationListEditView.render({
            hk: hk.substring(0, hk.lastIndexOf(',')),
            car: car.substring(0, car.lastIndexOf(',')),
            GetJFperson: JSON.parse(GetJFperson_),
            bindings: bindings,//调用点击事件
        });
    }

    //获取技服人员
    function GetJFperson() {
        var GetValue = "";//
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetJFperson';
        //console.log("接口API:" + ajaxUrl);
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                console.log(JSON.parse(data));
                GetValue = data;
            }
        });
        //console.log("根据id获取值:" + GetValue);
        return GetValue;
    }

    //编辑维护信息
    function EditMaintain() {

        //获得选中的值
        var v = $("#DutyManValue ").val();
        //赋值给隐藏文本框
        $("#DutyMan").val(v);
        console.log("技服：" + $("#DutyMan").val());

        console.log("取到表单数据:" + $("#TaskAllocationListEditForm").serialize());

        var ajaxUrl = app.postUrl + 'AppMaintainData/TaskAllocationListEdit';
        app.f7.request({
            url: ajaxUrl,
            data: $("#TaskAllocationListEditForm").serialize(),
            method: "Post",
            async: false,//必须要同步，而不是异步
            error: function (xhr, status) {
                app.f7.dialog.alert(status);
            },
            success: function (data, status, xhr) {
                console.log(data);
                //var jsonobj=JSON.parse(data);
                //app.f7.alert(jsonobj.message);
                if (data > 0) {
                    app.f7.dialog.alert("任务分配成功!");//提示框
                } else {
                    app.f7.dialog.alert("任务分配失败!");//提示框
                }
            }
        });
    }

    //将初始化返回
    return {
        init: init
    };
});
define(["app", "js/TaskAllocationList/TaskAllocationListView", "jquery"], function (app, TaskAllocationListView, $) {

    var Area = "";//所点击的区域值
    //定义点击
    var bindings = [{
        //点击展开按钮,组下全选/全不选
        element: '.item-link-All',
        event: 'click',
        handler: GetTaskAllocationListCar
    },
	{
	    //点击子项，只要子项有一个选中，父项就选中
	    element: '.item-link-this',
	    event: 'click',
	    handler: GetTaskThisocationListCar
	},
    {
        //分配任务
        element: '.item-link-FP',
        event: 'click',
        handler: FP
    },
    ];

    //初始化
    function init(query) {
        console.log("_____________________________客户任务分配-列表____________________________________");
        console.log("点击的区域:" + query.Area);
        Area = query.Area;
        var GetMaintainZFDta = GetMaintainZF(app.user.id);//判断是否是技服组长
        var GetTaskAllocation_ = GetTaskAllocation();
        //console.log(GetTaskAllocation);
        TaskAllocationListView.render({
            type: GetMaintainZFDta,
            JFAreaList: JSON.parse(GetTaskAllocation_),
            bindings: bindings,//调用点击事件 
        });
    }

    var jfArea = "";//当前登录用户的负责区域
    var realName = "";//当前用户姓名
    var postName = "";//岗位
    //获得当前登录用户，判断是否是技服组长
    function GetMaintainZF(UserID) {
        var type = ""
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetMaintainZF?UserID=' + UserID;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log("当前用户信息:" + data);
                var data_ = JSON.parse(data)

                //console.log("id:" + data_.id);
                //console.log("真实姓名:" + data_.realName);
                //console.log("岗位:" + data_.postName);
                //console.log("技服区域:" + data_.jfArea);

                //判断岗位，【超级管理员】可以看到全部技服，【技服管理员】可以看到全部技服人员，【技服组长】可以看到区域下的技服成员
                if (data_.realName == "超级管理员" || data_.postName == "技服管理员" || data_.postName == "技服组长") {
                    console.log("是技服");
                    type = "1";
                } else {
                    //当前用户不为技服时
                    app.f7.dialog.alert("当前用户不为【技服组长】或【技服管理员】");//提示框
                    type = null;
                }
                jfArea = data_.jfArea;
                realName = data_.realName;
                postName = data_.postName;
            }
        });

        return type;
    }

    //查询客户分组及客户下车辆
    function GetTaskAllocation() {
        var KHinfo = ""
        var ajaxUrl = app.postUrl + 'AppMaintainData/GetTaskAllocationList?jfArea=' + Area + "&realName=" + realName + "&postName=" + postName;//;//定义接口Ip
        app.f7.request({
            url: ajaxUrl,
            method: "Post",
            async: false,//必须要同步，而不是异步
            success: function (data, status, xhr) {
                //console.log("客户信息:" + JSON.parse(data));
                KHinfo = data;
            }
        });
        return KHinfo;
    }


    //点击事件，组下全选/全不选
    function GetTaskAllocationListCar() {
		//checkbox点击事件
        $(":checkbox[name='demo-']").click(function () {
			console.log("点击......");
            var _cbid = $(this).attr('id'); //获取父级的id元素
            console.log("父级id:" + _cbid);

            if (_cbid) {
                //判断是否有元素，有的话则是父级复选框
                var _isChecked = $(this).is(":checked"); //获取是否选中
				//根据父级是否选中的状态设置子级的状态
                $(":checkbox[id='demo-" + _cbid + "']").attr("checked", _isChecked);
            } 

        });
    }

	function GetTaskThisocationListCar(){
		//checkbox点击事件
		$(":checkbox[name='demo-checkbox']").click(function () {
			console.log("子级点击......");
			var _cbid = $(this).attr('id'); //获取父级的id元素
			console.log("子级id:" + _cbid);
			
			//获得父项的name
			var b2 = _cbid.substring(_cbid.indexOf("-")+1);
			
			//获取选中的数量
			var ddr = $("input[type='demo-checkbox']:checked").length;
			console.log("需要的部分:" + ddr);
			
			//父项属于选中状态
			$(":checkbox[id='" + b2 + "']").attr("checked", true);
		});
		
	}

    //点击分配任务
    function FP() {
        var obj_F = document.getElementsByName("demo-");//选择所有name="interest"的对象，返回数组
        var s_ = '';//如果这样定义var s;变量s中会默认被赋个null值
        var count = 0;//选中的数量
        for (var i = 0; i < obj_F.length; i++) {
            if (obj_F[i].checked) {
                //取到对象数组后，我们来循环检测它是不是被选中
                s_ += obj_F[i].value + ',';   //如果选中，将value添加到变量s中    
                count += 1;
            }
        }
        console.log("父级" + s_);
        console.log(count);
        localStorage.setItem("HK", s_);//加入缓存
        //当分组没选中时提示
        if (count < 1) {
            app.f7.dialog.alert("请选中【客户名称】!");
            return false;
        }
        //选中数量大于1时，提示只能选中一个分组
        if (count > 1) {
            app.f7.dialog.alert("只能选择一个【客户名称】!");//提示框
            return false;
        } else {
            type_biaoshi = "1";
            var obj = document.getElementsByName("demo-checkbox");//获得子级对象
            var s = '';//如果这样定义var s;变量s中会默认被赋个null值
            var count_car = 0;
            for (var i = 0; i < obj.length; i++) {
                //取到对象数组后，我们来循环检测它是不是被选中
                if (obj[i].checked) {
                    s += obj[i].value + ',';   //如果选中，将value添加到变量s中 
                    count_car += 1;
                }
            }
            if (count_car < 1) {
                app.f7.dialog.alert("当前未选中车辆!");//提示框
                return false;
            } else {
                type_biaoshi = "1";
                console.log("子级:" + s);
                console.log(count_car);
                localStorage.setItem("car", s);//加入缓存
            }
        }

    }

    //将初始化返回
    return {
        init: init
    };
});
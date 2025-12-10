define(function () {
    //路由设置：页面指向
    var routes = [
        // Index page
        {
            path: '/',
            url: './index.html',
            name: 'home',
        },
        // About page
        {
            path: '/about/',
            url: './pages/about.html',
            name: 'about',
        },
        // Right Panel pages
        {
            path: '/panel-right-1/',
            content: '\
	      <div class="page">\
	        <div class="navbar">\
	          <div class="navbar-bg"></div>\
	          <div class="navbar-inner sliding">\
	            <div class="left">\
	              <a href="#" class="link back">\
	                <i class="icon icon-back"></i>\
	                <span class="if-not-md">Back</span>\
	              </a>\
	            </div>\
	            <div class="title">Panel Page 1</div>\
	          </div>\
	        </div>\
	        <div class="page-content">\
	          <div class="block">\
	            <p>This is a right panel page 1</p>\
	            <p>Lorem ipsum dolor sit amet, consectetur adipisicing elit. Quo saepe aspernatur inventore dolorum voluptates consequatur tempore ipsum! Quia, incidunt, aliquam sit veritatis nisi aliquid porro similique ipsa mollitia eaque ex!</p>\
	          </div>\
	        </div>\
	      </div>\
	    ',
        },
        {
            path: '/panel-right-2/',
            content: '\
	      <div class="page">\
	        <div class="navbar">\
	          <div class="navbar-bg"></div>\
	          <div class="navbar-inner sliding">\
	            <div class="left">\
	              <a href="#" class="link back">\
	                <i class="icon icon-back"></i>\
	                <span class="if-not-md">Back</span>\
	              </a>\
	            </div>\
	            <div class="title">Panel Page 2</div>\
	          </div>\
	        </div>\
	        <div class="page-content">\
	          <div class="block">\
	            <p>This is a right panel page 2</p>\
	            <p>Lorem ipsum dolor sit amet, consectetur adipisicing elit. Quo saepe aspernatur inventore dolorum voluptates consequatur tempore ipsum! Quia, incidunt, aliquam sit veritatis nisi aliquid porro similique ipsa mollitia eaque ex!</p>\
	          </div>\
	        </div>\
	      </div>\
	    ',
        },

        // Components
        {
            path: '/accordion/',
            url: './pages/accordion.html',
        },
        {
            path: '/action-sheet/',
            componentUrl: './pages/action-sheet.html',
        },
        {
            path: '/appbar/',
            componentUrl: './pages/appbar.html',
        },
        {
            path: '/badge/',
            componentUrl: './pages/badge.html',
        },
        {
            path: '/buttons/',
            url: './pages/buttons.html',
        },
        {
            path: '/calendar/',
            componentUrl: './pages/calendar.html',
        },
        {
            path: '/calendar-page/',
            componentUrl: './pages/calendar-page.html',
        },
        {
            path: '/cards/',
            url: './pages/cards.html',
        },
        {
            path: '/cards-expandable/',
            url: './pages/cards-expandable.html',
        },
        {
            path: '/chips/',
            componentUrl: './pages/chips.html',
        },
        {
            path: '/color-picker/',
            componentUrl: './pages/color-picker.html',
        },
        {
            path: '/contacts-list/',
            url: './pages/contacts-list.html',
        },
        {
            path: '/content-block/',
            url: './pages/content-block.html',
        },
        {
            path: '/data-table/',
            componentUrl: './pages/data-table.html',
        },
        {
            path: '/dialog/',
            componentUrl: './pages/dialog.html',
        },
        {
            path: '/elevation/',
            url: './pages/elevation.html',
        },
        {
            path: '/fab/',
            url: './pages/fab.html',
        },
        {
            path: '/fab-morph/',
            url: './pages/fab-morph.html',
        },
        {
            path: '/form-storage/',
            url: './pages/form-storage.html',
        },
        {
            path: '/gauge/',
            componentUrl: './pages/gauge.html',
        },
        {
            path: '/grid/',
            url: './pages/grid.html',
        },
        {
            path: '/icons/',
            componentUrl: './pages/icons.html',
        },
        {
            path: '/infinite-scroll/',
            componentUrl: './pages/infinite-scroll.html',
        },
        {
            path: '/inputs/',
            url: './pages/inputs.html',
        },
        {
            path: '/lazy-load/',
            url: './pages/lazy-load.html',
        },
        {// 列表 page
            path: '/list/',
            url: './pages/list.html',
        },
        {
            path: '/list-index/',
            componentUrl: './pages/list-index.html',
        },
        {
            path: '/login-screen/',
            componentUrl: './pages/login-screen.html',
        },
        {
            path: '/login-screen-page/',
            componentUrl: './pages/login-screen-page.html',
        },
        {
            path: '/menu/',
            componentUrl: './pages/menu.html',
        },
        {
            path: '/messages/',
            componentUrl: './pages/messages.html',
        },
        {
            path: '/navbar/',
            url: './pages/navbar.html',
        },
        {
            path: '/navbar-hide-scroll/',
            url: './pages/navbar-hide-scroll.html',
        },
        {
            path: '/notifications/',
            componentUrl: './pages/notifications.html',
        },
        {
            path: '/panel/',
            url: './pages/panel.html',
        },
        {
            path: '/photo-browser/',
            componentUrl: './pages/photo-browser.html',
        },
        {
            path: '/picker/',
            componentUrl: './pages/picker.html',
        },
        {
            path: '/popup/',
            componentUrl: './pages/popup.html',
        },
        {
            path: '/popover/',
            url: './pages/popover.html',
        },
        {
            path: '/preloader/',
            componentUrl: './pages/preloader.html',
        },
        {
            path: '/progressbar/',
            componentUrl: './pages/progressbar.html',
        },
        {
            path: '/pull-to-refresh/',
            componentUrl: './pages/pull-to-refresh.html',
        },
        {
            path: '/radio/',
            url: './pages/radio.html',
        },
        {
            path: '/range/',
            componentUrl: './pages/range.html',
        },
        {
            path: '/searchbar/',
            url: './pages/searchbar.html',
        },
        {
            path: '/searchbar-expandable/',
            url: './pages/searchbar-expandable.html',
        },
        {
            path: '/sheet-modal/',
            componentUrl: './pages/sheet-modal.html',
        },
        {
            path: '/skeleton/',
            componentUrl: './pages/skeleton.html',
        },
        {
            path: '/smart-select/',
            url: './pages/smart-select.html',
        },
        {
            path: '/sortable/',
            url: './pages/sortable.html',
        },
        {
            path: '/stepper/',
            componentUrl: './pages/stepper.html',
        },
        {
            path: '/subnavbar/',
            url: './pages/subnavbar.html',
        },
        {
            path: '/subnavbar-title/',
            url: './pages/subnavbar-title.html',
        },
        {
            path: '/swiper/',
            url: './pages/swiper.html',
            routes: [
                {
                    path: 'swiper-horizontal/',
                    url: './pages/swiper-horizontal.html',
                },
                {
                    path: 'swiper-vertical/',
                    url: './pages/swiper-vertical.html',
                },
                {
                    path: 'swiper-space-between/',
                    url: './pages/swiper-space-between.html',
                },
                {
                    path: 'swiper-multiple/',
                    url: './pages/swiper-multiple.html',
                },
                {
                    path: 'swiper-nested/',
                    url: './pages/swiper-nested.html',
                },
                {
                    path: 'swiper-loop/',
                    url: './pages/swiper-loop.html',
                },
                {
                    path: 'swiper-3d-cube/',
                    url: './pages/swiper-3d-cube.html',
                },
                {
                    path: 'swiper-3d-coverflow/',
                    url: './pages/swiper-3d-coverflow.html',
                },
                {
                    path: 'swiper-3d-flip/',
                    url: './pages/swiper-3d-flip.html',
                },
                {
                    path: 'swiper-fade/',
                    url: './pages/swiper-fade.html',
                },
                {
                    path: 'swiper-scrollbar/',
                    url: './pages/swiper-scrollbar.html',
                },
                {
                    path: 'swiper-gallery/',
                    componentUrl: './pages/swiper-gallery.html',
                },
                {
                    path: 'swiper-custom-controls/',
                    url: './pages/swiper-custom-controls.html',
                },
                {
                    path: 'swiper-parallax/',
                    url: './pages/swiper-parallax.html',
                },
                {
                    path: 'swiper-lazy/',
                    url: './pages/swiper-lazy.html',
                },
                {
                    path: 'swiper-pagination-progress/',
                    url: './pages/swiper-pagination-progress.html',
                },
                {
                    path: 'swiper-pagination-fraction/',
                    url: './pages/swiper-pagination-fraction.html',
                },
                {
                    path: 'swiper-zoom/',
                    url: './pages/swiper-zoom.html',
                },
            ],
        },
        {
            path: '/swipeout/',
            componentUrl: './pages/swipeout.html',
        },
        {
            path: '/tabs/',
            url: './pages/tabs.html',
        },
        {
            path: '/tabs-static/',
            url: './pages/tabs-static.html',
        },
        {
            path: '/tabs-animated/',
            url: './pages/tabs-animated.html',
        },
        {
            path: '/tabs-swipeable/',
            url: './pages/tabs-swipeable.html',
        },
        {
            path: '/tabs-routable/',
            url: './pages/tabs-routable.html',
            tabs: [
                {
                    path: '/',
                    id: 'tab1',
                    content: ' \
	        <div class="block"> \
	          <p>Tab 1 content</p> \
	          <p>Lorem ipsum dolor sit amet, consectetur adipisicing elit. Ullam enim quia molestiae facilis laudantium voluptates obcaecati officia cum, sit libero commodi. Ratione illo suscipit temporibus sequi iure ad laboriosam accusamus?</p> \
	          <p>Saepe explicabo voluptas ducimus provident, doloremque quo totam molestias! Suscipit blanditiis eaque exercitationem praesentium reprehenderit, fuga accusamus possimus sed, sint facilis ratione quod, qui dignissimos voluptas! Aliquam rerum consequuntur deleniti.</p> \
	          <p>Totam reprehenderit amet commodi ipsum nam provident doloremque possimus odio itaque, est animi culpa modi consequatur reiciendis corporis libero laudantium sed eveniet unde delectus a maiores nihil dolores? Natus, perferendis.</p> \
	        </div> \
	        ',
                },
                {
                    path: '/tab2/',
                    id: 'tab2',
                    content: '\
	        <div class="block"> \
	          <p>Tab 2 content</p> \
	          <p>Suscipit, facere quasi atque totam. Repudiandae facilis at optio atque, rem nam, natus ratione cum enim voluptatem suscipit veniam! Repellat, est debitis. Modi nam mollitia explicabo, unde aliquid impedit! Adipisci!</p> \
	          <p>Deserunt adipisci tempora asperiores, quo, nisi ex delectus vitae consectetur iste fugiat iusto dolorem autem. Itaque, ipsa voluptas, a assumenda rem, dolorum porro accusantium, officiis veniam nostrum cum cumque impedit.</p> \
	          <p>Laborum illum ipsa voluptatibus possimus nesciunt ex consequatur rem, natus ad praesentium rerum libero consectetur temporibus cupiditate atque aspernatur, eaque provident eligendi quaerat ea soluta doloremque. Iure fugit, minima facere.</p> \
	        </div> \
	        ',
                },
                {
                    path: '/tab3/',
                    id: 'tab3',
                    content: '\
	        <div class="block"> \
	          <p>Tab 3 content</p> \
	          <p>Lorem ipsum dolor sit amet, consectetur adipisicing elit. Ullam enim quia molestiae facilis laudantium voluptates obcaecati officia cum, sit libero commodi. Ratione illo suscipit temporibus sequi iure ad laboriosam accusamus?</p> \
	          <p>Deserunt adipisci tempora asperiores, quo, nisi ex delectus vitae consectetur iste fugiat iusto dolorem autem. Itaque, ipsa voluptas, a assumenda rem, dolorum porro accusantium, officiis veniam nostrum cum cumque impedit.</p> \
	          <p>Laborum illum ipsa voluptatibus possimus nesciunt ex consequatur rem, natus ad praesentium rerum libero consectetur temporibus cupiditate atque aspernatur, eaque provident eligendi quaerat ea soluta doloremque. Iure fugit, minima facere.</p> \
	        </div> \
	        ',
                },
            ],
        },
        {
            path: '/text-editor/',
            componentUrl: './pages/text-editor.html'
        },
        {
            path: '/toast/',
            componentUrl: './pages/toast.html',
        },
        {
            path: '/toggle/',
            url: './pages/toggle.html',
        },
        {
            path: '/toolbar-tabbar/',
            componentUrl: './pages/toolbar-tabbar.html',
            routes: [
                {
                    path: 'tabbar/',
                    componentUrl: './pages/tabbar.html',
                },
                {
                    path: 'tabbar-labels/',
                    componentUrl: './pages/tabbar-labels.html',
                },
                {
                    path: 'tabbar-scrollable/',
                    componentUrl: './pages/tabbar-scrollable.html',
                },
                {
                    path: 'toolbar-hide-scroll/',
                    url: './pages/toolbar-hide-scroll.html',
                },
            ],
        },
        {
            path: '/tooltip/',
            componentUrl: './pages/tooltip.html',
        },
        {
            path: '/treeview/',
            componentUrl: './pages/treeview.html',
        },
        {
            path: '/timeline/',
            url: './pages/timeline.html',
        },
        {
            path: '/timeline-vertical/',
            url: './pages/timeline-vertical.html',
        },
        {
            path: '/timeline-horizontal/',
            url: './pages/timeline-horizontal.html',
        },
        {
            path: '/timeline-horizontal-calendar/',
            url: './pages/timeline-horizontal-calendar.html',
        },
        {
            path: '/virtual-list/',
            componentUrl: './pages/virtual-list.html',
        },
        {
            path: '/virtual-list-vdom/',
            componentUrl: './pages/virtual-list-vdom.html',
        },
        {
            path: '/vi/',
            componentUrl: './pages/vi.html',
        },
        {
            path: '/vi-time/',
            componentUrl: './pages/vi-time.html',
        },
        {
            path: '/vi-xinde/',
            componentUrl: './pages/vi-xinde.html',
        },


        // Color Themes
        {
            path: '/color-themes/',
            componentUrl: './pages/color-themes.html',
        },

        // Effects
        {
            path: '/page-transitions/',
            componentUrl: './pages/page-transitions.html',
        },
        {
            path: '/page-transitions/:effect',
            componentUrl: './pages/page-transitions-effect.html',
        },

        // Page Loaders
        {
            path: '/page-loader-template7/:user/:userId/:posts/:postId/',
            templateUrl: './pages/page-loader-template7.html',
            // additional context
            options: {
                context: {
                    foo: 'bar',
                },
            },
        },
        {
            path: '/page-loader-component/user/:userId/posts/:postId/',
            componentUrl: './pages/page-loader-component.html',
            // additional context
            options: {
                context: {
                    foo: 'bar',
                },
            },
        },
        {
            path: '/master-detail/',
            url: './pages/master-detail-master.html',
            master: true,
            detailRoutes: [
                {
                    path: '/master-detail/:id/',
                    templateUrl: './pages/master-detail-detail.html',
                },
            ]
        },

        {
            path: '/contacts/',
            url: './html/contacts.html'
        },
        {
            path: '/contact/:id/',
            url: './html/contact.html'
        },
        //个人中心,路由指向,404必须在底下结尾，有功能直接接着按数组放即可
        {
            path: '/my/',
            url: './html/user/my.html',
        },
        // 任务中心 page
        {
            name: 'persona',
            path: '/persona/',
            url: './html/persona/persona.html',
        },
        //________________________________首页【当天安装任务】_________________________________________
        //安装单列表
        {
            name: 'InstallList',
            path: '/blockInstall/:Installlevel/:Sameday',
            url: './html/InstallList/InstallList.html',
        },
        //区域安装单列表
        {
            path: '/blockInstall/Area/:Area/Sameday/:Sameday',
            url: './html/InstallList/InstallList.html',
        },
        //安装单-安装详情
        {
            path: '/InstallDetails/id/:id/',
            templateUrl: './html/InstallDetails/InstallDetails.html',
        },
        //安装单-安装详情-异常登记
        {
            path: '/InstallAbnormalRegistration/id/:id/',
            templateUrl: './html/InstallAbnormalRegistration/InstallAbnormalRegistration.html',
        },
        //新建安装单
        {
            path: '/InstallAddDetails/InstallID/:InstallID/',
            templateUrl: './html/InstallAddDetails/InstallAddDetails.html',
        },
        // 组员当天维护任务 page________________【我的任务】组员维护任务模块________________________
        {
            path: '/TeamMemberTask/Sameday/:Sameday/JFName/:JFName/',
            url: './html/TeamMemberTask/TeamMemberTask.html',
        },
        //组员次日维护任务
        {
            path: '/TeamMemberTask_NextDay/Sameday/:Sameday/JFName/:JFName/',
            url: './html/TeamMemberTask_NextDay/TeamMemberTask_NextDay.html',
        },
        // 组员维护任务列表 page
        {
            name: 'TeamMemberTaskList',
            path: '/blockTeamMemberTaskList/:Maintainlevel/:Sameday/:JFName',
            url: './html/TeamMemberTaskList/TeamMemberTaskList.html',
        },
        //_________________________________________________________________________
        // 维护单 page
        {
            name: 'personalist',
            path: '/block/:Maintainlevel/:Sameday',
            url: './html/personalist/personalist.html',
        },
        //区域维护单列表
        {
            path: '/block/Area/:Area/Sameday/:Sameday',
            url: './html/personalist/personalist.html',
        },
        // 维护单下的车辆 page
        {
            path: '/personalistMaintain/CostomerName/:CostomerName/Maintainlevel/:Maintainlevel/Sameday/:Sameday/UserID/:UserID/',
            templateUrl: './html/personalistMaintain/personalistMaintain.html',
        },
        //维护单车辆处理
        {
            path: '/personalistMaintainprocess/id/:id/',
            templateUrl: './html/personalistMaintainprocess/personalistMaintainprocess.html',
        },
        //新增维护单车辆
        {
            path: '/personalistMaintainprocess_Add/',
            templateUrl: './html/personalistMaintainprocess_Add/personalistMaintainprocess_Add.html',
        },
        //新增维护单车辆-查出车牌和车辆类型
        {
            path: '/personalistMaintainprocess_AddGet/carNum/:carNum/',
            templateUrl: './html/personalistMaintainprocess_AddGet/personalistMaintainprocess_AddGet.html',
        },
        //批量维护单处理
        {
            path: '/personalistMaintainprocess_Batch/',
            templateUrl: './html/personalistMaintainprocess_Batch/personalistMaintainprocess_Batch.html',
        },
        //维护单异常车辆记录
        {
            path: '/AbnormalRegistration/MaintainDataID/:MaintainDataID/',
            templateUrl: './html/AbnormalRegistration/AbnormalRegistration.html',
        },
        //________________________________首页【异常汇总】_________________________________________
        // 异常维护单的客户 page
        {
            name: 'AbnormalSumList',
            path: '/block/:Sameday',
            url: './html/AbnormalSumList/AbnormalSumList.html',
        },
        // 客户下异常维护单的车辆 page
        {
            path: '/AbnormalSumListMaintain/CostomerName/:CostomerName/Sameday/:Sameday/UserID/:UserID/',
            templateUrl: './html/AbnormalSumListMaintain/AbnormalSumListMaintain.html',
        },
        //异常维护单处理
        {
            path: '/AbnormalSumListMaintainprocess/id/:id/',
            templateUrl: './html/AbnormalSumListMaintainprocess/AbnormalSumListMaintainprocess.html',
        },
        //________________________________首页【完成情况:维护】_________________________________________
        // 已完成维护单的客户 page,block1为自定义路径
        {
            name: 'MaintainCompletionStatus',
            path: '/block1/:Sameday',
            url: './html/MaintainCompletionStatus/MaintainCompletionStatus.html',
        },
        // 客户下已完成维护单的车辆 page
        {
            path: '/MaintainCompletionStatusList/CostomerName/:CostomerName/Sameday/:Sameday/UserID/:UserID/',
            templateUrl: './html/MaintainCompletionStatusList/MaintainCompletionStatusList.html',
        },
        //已完成维护单处理
        {
            path: '/MaintainCompletionStatusListprocess/id/:id/',
            templateUrl: './html/MaintainCompletionStatusListprocess/MaintainCompletionStatusListprocess.html',
        },
        //________________________________首页【完成情况:安装结单】_______________________________________
        // 已完成维护单的客户 page,block1为自定义路径
        {
            name: 'InstallStatement',
            path: '/block_AZJD/:Sameday',
            url: './html/InstallStatement/InstallStatement.html',
        },
        //安装单-结单详情
        {
            path: '/InstallStatementDetails/id/:id/',
            templateUrl: './html/InstallStatementDetails/InstallStatementDetails.html',
        },
        //-----------------------【任务分配模块】---------------------------------------------------------
        //任务分配首页
        {
            path: '/TaskAllocation/',
            url: './html/TaskAllocation/TaskAllocation.html',
        },
        //区域客户列表
        {
            path: '/TaskAllocationList/Area/:Area/',
            url: './html/TaskAllocationList/TaskAllocationList.html',
        },
        //点击分配任务的编辑维护表单界面
        {
            path: '/TaskAllocationListEdit/',
            url: './html/TaskAllocationListEdit/TaskAllocationListEdit.html',
        },
        //-----------------------【历史维护任务模块】---------------------------------------------------------
        //历史维护任务-首页
        {
            path: '/HistoryMaintainDataHome/',
            url: './html/HistoryMaintainDataHome/HistoryMaintainDataHome.html',
        },
        //历史维护任务-列表
        {
            name: 'HistoryMaintainDataHomeList',
            path: '/block/:id/:timeStart/:timeEnd/:CostomerName/:MotorcadeName/:CarNum',
            url: './html/HistoryMaintainDataHomeList/HistoryMaintainDataHomeList.html',
        },
        //历史维护任务-维护单详情
        {
            path: '/HistoryMaintainDataHomeEdit/id/:id/',
            templateUrl: './html/HistoryMaintainDataHomeEdit/HistoryMaintainDataHomeEdit.html',
        },
        //-----------------------【历史安装任务模块】---------------------------------------------------------
        //历史安装任务-列表
        {
            name: 'HistoryInstallList',
            path: '/block_AZLS/:id/:timeStart/:timeEnd',
            url: './html/HistoryInstallList/HistoryInstallList.html',
        },
        //历史安装任务-安装单详情
        {
            path: '/HistoryInstallEdit/id/:id/',
            templateUrl: './html/HistoryInstallEdit/HistoryInstallEdit.html',
        },
        // Default route (404 page). MUST BE THE LAST
        {
            path: '(.*)',
            url: './pages/404.html',
        },

    ];
    return {
        routes: routes
    };
});

